using System.Globalization;
using System.IO;
using System.Windows.Threading;
using GamingTweaker.Core.Engine;
using GamingTweaker.Core.Model;

namespace GamingTweaker.ViewModels;

/// <summary>Etwas, das sich über die Liste legt: Rückfrage, Fortschritt oder Ergebnis.</summary>
public abstract class Overlay : Observable;

public sealed class QuestionOverlay : Overlay
{
    private readonly TaskCompletionSource<bool> _answer = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly DispatcherTimer? _timer;
    private int _secondsLeft;

    public QuestionOverlay(string title, string text, string yes, string? no, IReadOnlyList<string>? warnings = null, int timeoutSeconds = 0)
    {
        (Title, Text, Yes, No, Warnings) = (title, text, yes, no, warnings ?? []);
        YesCommand = new Command(() => Finish(true));
        NoCommand = new Command(() => Finish(false));
        if (timeoutSeconds <= 0) return;
        _secondsLeft = timeoutSeconds;
        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _timer.Tick += (_, _) =>
        {
            SecondsLeft--;
            if (SecondsLeft <= 0) Finish(false);
        };
        _timer.Start();
    }

    public string Title { get; }
    public string Text { get; }
    public string Yes { get; }
    public string? No { get; }
    public IReadOnlyList<string> Warnings { get; }
    public Command YesCommand { get; }
    public Command NoCommand { get; }
    public int SecondsLeft { get => _secondsLeft; private set { if (Set(ref _secondsLeft, value)) Raise(nameof(Countdown)); } }
    public string Countdown => _timer is null ? "" : Tr($"Reverting in {SecondsLeft} {(SecondsLeft == 1 ? "second" : "seconds")}", $"Wird in {SecondsLeft} {(SecondsLeft == 1 ? "Sekunde" : "Sekunden")} zurückgestellt");
    public Task<bool> Answer => _answer.Task;

    private void Finish(bool yes)
    {
        _timer?.Stop();
        _answer.TrySetResult(yes);
    }
}

public sealed class ProgressOverlay : Overlay
{
    private string _current = Tr("Creating a restore point. This can take a minute.", "Wiederherstellungspunkt wird angelegt. Das kann eine Minute dauern.");
    private double _fraction;
    public string Current { get => _current; set => Set(ref _current, value); }
    public double Fraction { get => _fraction; set => Set(ref _fraction, value); }
}

public sealed class AboutOverlay(string version, Command openProject, Command close) : Overlay
{
    public string Title => $"PC Gaming Tweaker {version}";
    public string Licences { get; } = ReadLicences();
    public Command OpenProject => openProject;
    public Command Close => close;

    private static string ReadLicences()
    {
        using var reader = new StreamReader(typeof(AboutOverlay).Assembly.GetManifestResourceStream("Lizenzen")!);
        return reader.ReadToEnd();
    }
}

public sealed record ResultLine(string Title, string Status, string? Detail, string Tone);

public sealed class ResultOverlay(string title, string summary, IReadOnlyList<ResultLine> lines, IReadOnlyList<ResultLine> quiet, bool offerRestart,
    string? logPath, Command close, Command restart, Command openLog) : Overlay
{
    public string Title => title;
    public string Summary => summary;
    public IReadOnlyList<ResultLine> Lines => lines;
    public IReadOnlyList<ResultLine> Quiet => quiet;
    public bool HasQuiet => quiet.Count > 0;
    public string QuietTitle => Tr($"{quiet.Count} not selected or not applicable", $"{quiet.Count} abgewählt oder nicht anwendbar");
    public bool OfferRestart => offerRestart;
    public bool HasLog => logPath is not null;
    public Command Close => close;
    public Command Restart => restart;
    public Command OpenLog => openLog;

    public static ResultLine Line(TweakResult r) => new(r.Title, r.Status.Text(), r.Detail, r.Status switch
    {
        TweakStatus.Failed => "Bad",
        TweakStatus.RestartRequired => "Warn",
        TweakStatus.Success or TweakStatus.WouldChange => "Good",
        _ => "Quiet",
    });

    public static ResultLine Line(UndoResult r) => r.Status switch
    {
        UndoStatus.Restored => new(r.Title, r.RestartRequired ? Tr("restored, restart needed", "zurückgesetzt, Neustart nötig") : Tr("restored", "zurückgesetzt"), r.Detail, r.RestartRequired ? "Warn" : "Good"),
        UndoStatus.AlreadyOriginal => new(r.Title, Tr("was already in its original state", "war schon im Ausgangszustand"), r.Detail, "Quiet"),
        UndoStatus.KeptUserValue => new(r.Title, Tr("your own change was kept", "deine eigene Änderung blieb erhalten"), r.Detail, "Quiet"),
        _ => new(r.Title, Tr("failed", "fehlgeschlagen"), r.Detail, "Bad"),
    };
}

public sealed class UndoItem(string tweakId, string title, DateTimeOffset time) : Observable
{
    private bool _isChecked;
    public string TweakId => tweakId;
    public string Title => title;
    public string When => time.ToLocalTime().ToString(Tr("d MMM yyyy, HH:mm", "dd.MM.yyyy, HH:mm"), CultureInfo.InvariantCulture);
    public bool IsChecked { get => _isChecked; set => Set(ref _isChecked, value); }
}

public sealed class UndoOverlay(IReadOnlyList<UndoItem> items, Action<IReadOnlyList<string>> undo, Command close) : Overlay
{
    public IReadOnlyList<UndoItem> Items => items;
    public bool IsEmpty => items.Count == 0;
    public Command Close => close;
    public Command SelectAll { get; } = new(() => { foreach (var i in items) i.IsChecked = true; });
    public Command Undo { get; } = new(() => undo(items.Where(i => i.IsChecked).Select(i => i.TweakId).ToList()), () => items.Any(i => i.IsChecked));
}
