using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Windows.Data;
using System.Windows.Threading;
using GamingTweaker.Core;
using GamingTweaker.Core.Catalog;
using GamingTweaker.Core.Engine;
using GamingTweaker.Core.Hardware;
using GamingTweaker.Core.Model;
using GamingTweaker.Services;

namespace GamingTweaker.ViewModels;

public enum PageKind { Tweaks, Startup, Hints, TechTool }

public sealed class NavItem(Func<string> title, PageKind page, TweakCategory? category = null) : Observable
{
    private int _count;
    public string Title => title();
    public PageKind Page => page;
    public TweakCategory? Category => category;
    public int Count { get => _count; set { if (Set(ref _count, value)) Raise(nameof(CountText)); } }
    public void Refresh() => Raise(nameof(Title));
    public string CountText => Count > 0 ? Count.ToString() : "";
}

/// <summary>Einer der drei Knöpfe, die eine ganze Auswahl setzen.</summary>
public sealed class PresetButton(Preset preset, Func<string> title, Func<string> text, Command select) : Observable
{
    private int _count;
    private bool _isActive;
    public Preset Preset => preset;
    public string Title => title();
    public string Text => text();
    public Command Select => select;
    public bool IsRisky => preset == Preset.All;
    /// <summary>So viele Tweaks wählt der Knopf auf diesem PC aus.</summary>
    public int Count { get => _count; set => Set(ref _count, value); }
    /// <summary>Die aktuelle Auswahl ist genau die dieses Knopfs.</summary>
    public bool IsActive { get => _isActive; set => Set(ref _isActive, value); }
    public void Refresh() => Raise("");
}

public sealed class MainViewModel : Observable, IInteraction
{
    private readonly IAppServices _services;
    private readonly Dispatcher _dispatcher = Dispatcher.CurrentDispatcher;
    private PcState _pc;
    private GpuMode? _mode;
    private NavItem _selectedNav;
    private Overlay? _overlay;
    private string _search = "";
    private bool _isBusy, _refreshing;
    private Preset? _chosen;

    public MainViewModel(IAppServices services, PcState pc)
    {
        _services = services;
        _pc = pc;
        Nav =
        [
            new(() => Tr("All tweaks", "Alle Tweaks"), PageKind.Tweaks),
            new(() => "Windows", PageKind.Tweaks, TweakCategory.Windows),
            new(() => Tr("Performance", "Leistung"), PageKind.Tweaks, TweakCategory.Performance),
            new(() => Tr("Graphics", "Grafik"), PageKind.Tweaks, TweakCategory.Graphics),
            new(() => Tr("Network", "Netzwerk"), PageKind.Tweaks, TweakCategory.Network),
            new(() => Tr("Privacy", "Datenschutz"), PageKind.Tweaks, TweakCategory.Privacy),
            new(() => Tr("Startup", "Autostart"), PageKind.Startup, TweakCategory.Startup),
            new(() => Tr("BIOS and notes", "BIOS und Hinweise"), PageKind.Hints),
            new(() => "Chris Titus Tech Tool", PageKind.TechTool),
        ];
        _selectedNav = Nav[0];
        View = CollectionViewSource.GetDefaultView(Rows);
        View.Filter = o => Shows((TweakRow)o);
        View.GroupDescriptions.Add(new PropertyGroupDescription(nameof(TweakRow.Group)));
        View.SortDescriptions.Add(new SortDescription(nameof(TweakRow.Group), ListSortDirection.Ascending));
        View.SortDescriptions.Add(new SortDescription(nameof(TweakRow.Order), ListSortDirection.Ascending));

        Presets =
        [
            Button(Preset.Recommended, () => Tr("Recommended", "Empfohlen"),
                () => Tr("All recommended tweaks. Nothing that may affect anti-cheat.", "Alle empfohlenen Tweaks. Nichts, was Anti-Cheat betreffen kann.")),
            Button(Preset.RecommendedAndOptional, () => Tr("Recommended + Optional", "Empfohlen + Optional"),
                () => Tr("Also all optional tweaks and startup programs. Nothing that may affect anti-cheat.", "Dazu alle optionalen Tweaks und Autostart-Programme. Nichts, was Anti-Cheat betreffen kann.")),
            Button(Preset.All, () => Tr("All", "Alle"),
                () => Tr("Everything this PC allows, including risks for anti-cheat and security.", "Alles, was auf diesem PC geht, auch mit Risiko für Anti-Cheat und Sicherheit.")),
        ];
        PresetButton Button(Preset preset, Func<string> title, Func<string> text) => new(preset, title, text, new Command(async () => await ApplyPresetAsync(preset), Idle));
        SelectSection = new Command(() => Select(_ => true), Idle);
        SelectNone = new Command(() => Select(_ => false, everywhere: SelectedNav == Nav[0]), Idle);
        Start = new Command(async () => await RunAsync(), () => Idle() && SelectedCount > 0);
        ShowUndo = new Command(OpenUndo, () => Idle() && !IsDryRun);
        Recheck = new Command(async () => await RecheckAsync(), Idle);
        OpenTechTool = new Command(async () => await TechToolAsync(), () => Idle() && !IsDryRun);
        ShowAbout = new Command(() => Overlay = new AboutOverlay(Version, new Command(() => _services.OpenUri(ProjectUrl)), new Command(CloseOverlay)), Idle);
        OpenDriverPage = new Command(() => _services.OpenUri(DriverUrl));
        OpenLink = new Command(p => { if (p is TweakRow { Tweak.SettingsUri: { } uri }) _services.OpenUri(uri); });
        OpenSource = new Command(p => { if (p is Hint { SourceUrl: { } uri }) _services.OpenUri(uri); });

        _mode = ModeSelector.Suggest(pc.Gpus).Mode;
        Rebuild(null);
    }

    public ObservableCollection<TweakRow> Rows { get; } = [];
    public ICollectionView View { get; }
    public IReadOnlyList<NavItem> Nav { get; }
    public ObservableCollection<Hint> Hints { get; } = [];

    public IReadOnlyList<PresetButton> Presets { get; }
    public Command SelectSection { get; }
    public Command SelectNone { get; }
    public Command Start { get; }
    public Command ShowUndo { get; }
    public Command Recheck { get; }
    public Command OpenTechTool { get; }
    public Command OpenDriverPage { get; }
    public Command ShowAbout { get; }
    public Command OpenLink { get; }
    public Command OpenSource { get; }

    private const string ProjectUrl = "https://github.com/lompos/pc-gaming-tweaker";
    private static string Version => typeof(MainViewModel).Assembly.GetName().Version!.ToString(3);
    public string AboutText => $"Version {Version}";

    public bool IsDryRun => _services.DryRun;
    public string StartText => IsDryRun ? Tr("Start test run", "Testlauf starten") : Tr("Start", "Starten");
    private bool Idle() => !IsBusy && Overlay is null;
    public bool IsBusy { get => _isBusy; private set => Set(ref _isBusy, value); }

    /// <summary>Beendet, sobald alle Zeilen ihren echten Zustand zeigen.</summary>
    public Task Ready { get; private set; } = Task.CompletedTask;

    // Kopfzeile

    private GpuInfo? Card => Mode is { } m ? ModeSelector.Target(m, _pc.Gpus) : null;
    public string CardName => Card?.Name ?? _pc.Gpus.OrderBy(g => g.Kind == GpuKind.Integrated).FirstOrDefault()?.Name ?? Tr("No graphics card detected", "Keine Grafikkarte erkannt");
    public string DriverText => (Card ?? _pc.Gpus.FirstOrDefault())?.StateText ?? "";
    public bool DriverOk => (Card ?? _pc.Gpus.FirstOrDefault())?.DriverUsable ?? false;
    public string SystemText => $"{(_pc.Info.IsLaptop ? "Laptop" : "Desktop")}, {_pc.Info.BuildText}";
    public IReadOnlyList<GpuInfo> Gpus => _pc.Gpus;
    public string HardwareTitle => Tr("Detected graphics", "Erkannte Grafik") + (_pc.Gpus.Count == 1 ? "" : $" ({_pc.Gpus.Count})");

    /// <summary>Gelbe Leiste unter der Kopfzeile, sonst null.</summary>
    public string? Notice
    {
        get
        {
            if (_pc.Problem is { } problem) return problem;
            if (Mode is not { } mode) return ModeSelector.Suggest(_pc.Gpus).Reason;
            if (mode == GpuMode.GeneralOnly && ModeSelector.Suggest(_pc.Gpus) is { Mode: GpuMode.GeneralOnly } none) return none.Reason;
            if (ModeSelector.Mismatch(mode, _pc.Gpus) is { } mismatch) return mismatch;
            return Card switch
            {
                null or { DriverUsable: true } => null,
                { State: DriverState.Missing } => Tr($"No graphics driver is installed for your {Card.Name}. Driver tweaks are locked.",
                    $"Für deine {Card.Name} ist kein Grafiktreiber installiert. Treiber-Tweaks sind gesperrt."),
                _ => Card.StateText + Tr(". Driver tweaks are locked.", ". Treiber-Tweaks sind gesperrt."),
            };
        }
    }

    public bool HasNotice => Notice is not null;
    public bool OfferDriver => Card is { DriverUsable: false, State: not DriverState.Disabled };
    private string DriverUrl => Card?.Vendor == GpuVendor.Amd ? $"https://www.amd.com/{Tr("en", "de")}/support/download/drivers.html" : $"https://www.nvidia.com/{Tr("en-us", "de-de")}/drivers/";

    // Modus

    public GpuMode? Mode
    {
        get => _mode;
        set
        {
            if (value is null || _mode == value || !Idle()) { Raise(); return; }
            _mode = value;
            RebuildKeepingSelection();
        }
    }

    /// <summary>Wirkt sofort. Auswahl, Modus und offener Bereich bleiben.</summary>
    public Language Language
    {
        get => Translation.Current;
        set
        {
            if (value == Translation.Current || !Idle()) return;
            Translation.Current = value;
            _services.SaveLanguage(value);
            UiText.Now.Refresh();
            foreach (var nav in Nav) nav.Refresh();
            foreach (var preset in Presets) preset.Refresh();
            Raise("");
            // Eine Karte ohne Treiber und ein Lesefehler tragen ihren Text schon seit der Erkennung in sich.
            if (_pc.Problem is not null || _pc.Gpus.Any(g => g.State == DriverState.Missing)) Ready = RecheckAsync();
            else RebuildKeepingSelection();
        }
    }

    public string AccentKey => Mode switch { GpuMode.Nvidia => "Nvidia", GpuMode.Amd => "Amd", _ => "General" };

    // Liste

    public NavItem SelectedNav
    {
        get => _selectedNav;
        set
        {
            if (value is null || !Set(ref _selectedNav, value)) return;
            Raise(nameof(Page));
            Raise(nameof(IsSection));
            Raise(nameof(ClearText));
            View.Refresh();
            Raise(nameof(IsListEmpty));
        }
    }

    public PageKind Page => SelectedNav.Page;
    public bool IsSection => SelectedNav.Category is not null;
    public string ClearText => IsSection ? Tr("Clear this section", "Diesen Bereich abwählen") : Tr("Clear selection", "Auswahl aufheben");

    public string Search
    {
        get => _search;
        set
        {
            if (!Set(ref _search, value)) return;
            View.Refresh();
            Raise(nameof(IsListEmpty));
        }
    }

    public bool IsListEmpty => View.IsEmpty;
    public string EmptyText => Search.Length > 0 ? Tr("Nothing found. Try another word.", "Nichts gefunden. Versuch ein anderes Wort.") : Page == PageKind.Startup ? Tr("No startup programs found.", "Keine Autostart-Programme gefunden.") : Tr("There are no tweaks here.", "Hier gibt es keine Tweaks.");
    public int SelectedCount => Rows.Count(r => r.IsChecked);
    public string SelectedText => SelectedCount switch { 0 => Tr("Nothing selected", "Nichts ausgewählt"), 1 => Tr("1 tweak selected", "1 Tweak ausgewählt"), var n => Tr($"{n} tweaks selected", $"{n} Tweaks ausgewählt") };

    public Overlay? Overlay { get => _overlay; private set { if (Set(ref _overlay, value)) Raise(nameof(HasOverlay)); } }
    public bool HasOverlay => Overlay is not null;

    private bool InPage(TweakRow row) =>
        SelectedNav.Category is { } category ? row.Tweak.Category == category : row.Tweak.Category != TweakCategory.Startup;

    private bool Shows(TweakRow row)
    {
        if (!InPage(row)) return false;
        return Search.Length == 0 || $"{row.Title} {row.Description} {row.Reason}".Contains(Search.Trim(), StringComparison.CurrentCultureIgnoreCase);
    }

    /// <summary>
    /// Galt gerade einer der drei Knöpfe, gilt er auch für die neue Liste. Wer von Nvidia auf AMD wechselt, bekommt so die passenden
    /// Treiber-Tweaks dazu. Eine von Hand geänderte Auswahl bleibt, wie sie ist.
    /// </summary>
    private void RebuildKeepingSelection() => Rebuild(Rows.Where(r => r.IsChecked).Select(r => r.Tweak.Id).ToHashSet(), ActivePreset);

    /// <param name="keep">Bisherige Auswahl; null heißt Vorauswahl wie beim ersten Öffnen.</param>
    private void Rebuild(HashSet<string>? keep, Preset? preset = null)
    {
        IReadOnlyList<Tweak> catalog;
        try
        {
            catalog = TweakCatalog.Build(_pc.System, _pc.Info, Mode ?? GpuMode.GeneralOnly, _pc.Gpus);
        }
        catch (Exception ex)
        {
            catalog = [];
            _pc = _pc with { Problem = Tr("The tweaks could not be loaded: ", "Die Tweaks ließen sich nicht laden: ") + ex.Message };
        }

        var options = Rows.Where(r => r.HasOptions).ToDictionary(r => r.Tweak.Id, r => r.Option!.Id);
        Rows.Clear();
        foreach (var tweak in catalog)
        {
            var row = new TweakRow(tweak, Rows.Count);
            if (options.TryGetValue(tweak.Id, out var option)) row.Option = tweak.FindOption(option);
            row.CheckedChanged += OnSelectionChanged;
            row.OptionChanged += r => _ = RefreshAsync([r]);
            Rows.Add(row);
        }
        foreach (var nav in Nav)
            nav.Count = nav.Page is PageKind.Tweaks or PageKind.Startup
                ? Rows.Count(r => nav.Category is null ? r.Tweak.Category != TweakCategory.Startup : r.Tweak.Category == nav.Category) : 0;

        foreach (var name in new[]
                 {
                     nameof(Mode), nameof(AccentKey), nameof(CardName), nameof(DriverText), nameof(DriverOk), nameof(SystemText), nameof(Gpus), nameof(HardwareTitle),
                     nameof(Notice), nameof(HasNotice), nameof(OfferDriver), nameof(IsListEmpty), nameof(EmptyText),
                 }) Raise(name);
        OnSelectionChanged();
        Ready = LoadAsync(keep, preset);
    }

    private async Task LoadAsync(HashSet<string>? keep, Preset? preset)
    {
        IsBusy = true;
        try
        {
            var (pc, mode) = (_pc, Mode ?? GpuMode.GeneralOnly);
            var hints = await Task.Run(() => Core.Catalog.Hints.Build(pc.System, pc.Info, mode, pc.Gpus, _services.ResizableBar));
            Hints.Clear();
            foreach (var hint in hints) Hints.Add(hint);
            await RefreshAsync(Rows.ToList());
            foreach (var row in Rows) row.IsChecked = preset is { } p ? Wants(p, row) : keep?.Contains(row.Tweak.Id) ?? row.Tweak.IsPreselected;
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>Wer zwischendurch in den Windows-Einstellungen etwas umstellt, soll das beim Zurückkommen gleich sehen.</summary>
    public async Task RefreshWhenBackAsync()
    {
        if (!Idle() || _refreshing) return;
        _refreshing = true;
        try { await RefreshAsync(Rows.ToList()); }
        finally { _refreshing = false; }
    }

    private async Task RefreshAsync(IReadOnlyList<TweakRow> rows)
    {
        var system = _pc.System;
        var states = await Task.Run(() =>
        {
            var recent = ChangedSinceBoot(system.User.Sid);
            return rows.Select(r => r.Inspect(system, recent.Contains(r.Tweak.Id))).ToList();
        });
        foreach (var (row, state) in rows.Zip(states)) row.Accept(state);
        OnSelectionChanged();
    }

    private HashSet<string> ChangedSinceBoot(string sid)
    {
        try
        {
            return new BackupStore(_services.BackupPath).Entries.Where(e => e.UserSid == sid && e.Applied is not null && e.Time > _services.WindowsStarted)
                .SelectMany(e => e.Owners).Select(o => o.TweakId).ToHashSet();
        }
        // Eine unlesbare Sicherung meldet das Programm beim Anwenden und Zurücksetzen. Die Liste soll sich trotzdem öffnen.
        catch (Exception ex) when (ex is BackupCorruptException or IOException or UnauthorizedAccessException) { return []; }
    }

    // Die drei Knöpfe

    /// <summary>
    /// Ersetzt die ganze Auswahl, egal welcher Bereich offen ist oder wonach gesucht wird. Angewendet wird dabei nichts.
    /// </summary>
    private async Task ApplyPresetAsync(Preset preset)
    {
        IsBusy = true;
        try
        {
            // Eine andere Variante kann anders verfügbar sein. Deshalb erst nachsehen, dann ankreuzen.
            var reset = Rows.Where(r => r.HasWorseOption).ToList();
            foreach (var row in reset) row.ResetOption();
            if (reset.Count > 0) await RefreshAsync(reset);
            foreach (var row in Rows) row.IsChecked = Wants(preset, row);
            _chosen = preset;
            OnSelectionChanged();
        }
        finally { IsBusy = false; }
    }

    private bool Wants(Preset preset, TweakRow row) => preset.Includes(row.Tweak)
        && (row.Tweak.Scope == TweakScope.General || !ModeSelector.IsSideGraphics(Mode ?? GpuMode.GeneralOnly, _pc.Gpus));

    /// <summary>Der zuletzt gedrückte Knopf, solange die Auswahl noch genau dazu passt.</summary>
    private Preset? ActivePreset => _chosen is { } chosen && Rows.All(r => r.IsChecked == (r.IsAvailable && Wants(chosen, r)) && !r.HasWorseOption) ? chosen : null;

    /// <summary>Rote Leiste über der Fußzeile, solange etwas mit Anti-Cheat-Risiko ausgewählt ist. Sonst null.</summary>
    public string? AntiCheatNotice
    {
        get
        {
            var titles = string.Join(", ", Rows.Where(r => r is { IsChecked: true, IsAntiCheat: true }).Select(r => r.Title));
            return titles.Length == 0 ? null : Tr("Anti-cheat risk: ", "Anti-Cheat-Risiko: ") + titles + ". " + AntiCheatRisk;
        }
    }

    public bool HasAntiCheatNotice => AntiCheatNotice is not null;
    private static string AntiCheatRisk => Tr("Games with anti-cheat may refuse to start. A ban can't be ruled out. Untick this if you play such games.",
        "Spiele mit Anti-Cheat starten damit eventuell nicht mehr. Eine Sperre lässt sich nicht ausschließen. Wähle das ab, wenn du solche Spiele spielst.");

    /// <summary>Wirkt nur auf den offenen Bereich. Autostart-Programme stehen nicht unter "Alle Tweaks".</summary>
    private void Select(Func<TweakRow, bool> which, bool everywhere = false)
    {
        foreach (var row in Rows.Where(r => everywhere || InPage(r))) row.IsChecked = which(row);
    }

    private void OnSelectionChanged()
    {
        Raise(nameof(SelectedCount));
        Raise(nameof(SelectedText));
        Raise(nameof(AntiCheatNotice));
        Raise(nameof(HasAntiCheatNotice));
        var active = ActivePreset;
        foreach (var button in Presets)
        {
            button.Count = Rows.Count(r => (r.IsAvailable || r.HasWorseOption) && Wants(button.Preset, r));
            button.IsActive = button.Preset == active;
        }
    }

    // Abläufe

    private async Task RecheckAsync()
    {
        IsBusy = true;
        try { _pc = await Task.Run(_services.Probe); }
        finally { IsBusy = false; }
        // Den gewählten Modus nur ersetzen, wenn er nicht mehr zur Hardware passt.
        if (Mode is null || ModeSelector.Mismatch(Mode.Value, _pc.Gpus) is not null || Mode == GpuMode.GeneralOnly)
            _mode = ModeSelector.Suggest(_pc.Gpus).Mode ?? _mode;
        RebuildKeepingSelection();
        await Ready;
    }

    private async Task RunAsync()
    {
        var chosen = Rows.Where(r => r.IsChecked).ToList();
        IsBusy = true;
        var extra = await Task.Run(() => chosen.Select(r => TryExtra(r.Tweak)).OfType<string>().ToList());
        IsBusy = false;
        var warnings = chosen.Where(r => r.IsSecurity || r.IsAntiCheat)
            .Select(r => $"{r.Title}: {(r.IsSecurity ? Tr("lowers security", "senkt die Sicherheit") : "")}{(r is { IsSecurity: true, IsAntiCheat: true } ? Tr(" and ", " und ") : "")}{(r.IsAntiCheat ? Tr("may affect anti-cheat", "kann Anti-Cheat betreffen") : "")}.")
            .Concat(extra).ToList();
        var discouraged = chosen.Where(r => r.Rating == Rating.NotRecommended).Select(r => r.Title).ToList();
        if (chosen.Any(r => r.IsAntiCheat)) warnings.Insert(0, Tr("Anti-cheat: ", "Anti-Cheat: ") + AntiCheatRisk);
        var startup = chosen.Where(r => r.Tweak.Category == TweakCategory.Startup).Select(r => r.Title).ToList();
        if (startup.Count > 0) warnings.Add(Tr("No longer start with Windows: ", "Starten nicht mehr mit Windows: ") + string.Join(", ", startup) + ".");
        if (discouraged.Count > 0) warnings.Add(Tr("Not recommended: ", "Nicht empfohlen: ") + string.Join(", ", discouraged) + ".");
        var text = IsDryRun
            ? Tr("The test run only shows what would change. Your PC stays as it is.", "Der Testlauf zeigt nur, was sich ändern würde. Dein PC bleibt unverändert.")
            : Tr("First the program creates a restore point and backs up all current values. If System Protection is off for the Windows drive, it is turned on for this.",
                "Vorher legt das Programm einen Wiederherstellungspunkt an und sichert alle bisherigen Werte. Ist der Computerschutz für das Windows-Laufwerk aus, wird er dafür eingeschaltet.");
        var untested = chosen.Count(r => r.IsUntested);
        if (untested > 0) text += "\n\n" + (untested == 1 ? Tr("One of the selected tweaks is marked \"untested\".", "Einer der ausgewählten Tweaks ist als „ungetestet“ markiert.")
            : Tr($"{untested} of the selected tweaks are marked \"untested\".", $"{untested} der ausgewählten Tweaks sind als „ungetestet“ markiert."));
        if (!await Ask(new QuestionOverlay(chosen.Count == 1 ? Tr("Apply 1 tweak?", "1 Tweak anwenden?") : Tr($"Apply {chosen.Count} tweaks?", $"{chosen.Count} Tweaks anwenden?"), text, StartText, Tr("Cancel", "Abbrechen"), warnings))) return;

        var progress = new ProgressOverlay();
        if (IsDryRun) progress.Current = Tr("Reading values.", "Werte werden gelesen.");
        Overlay = progress;
        IsBusy = true;
        var plan = Rows.Where(r => !r.IsLink && (r.IsChecked || r.Tweak.Category != TweakCategory.Startup)).Select(r => r.ToPlanItem()).ToList();
        var pc = _pc;
        string? logPath = null;
        try
        {
            var reporter = new Progress<RunProgress>(p =>
            {
                progress.Current = p.CurrentTitle;
                progress.Fraction = p.Total == 0 ? 0 : (double)p.Done / p.Total;
            });
            var report = await Task.Run(() =>
            {
                using var log = _services.OpenLog(pc, AccentKey);
                logPath = log.FilePath;
                return new TweakEngine(pc.System, new BackupStore(_services.BackupPath), this, log.Write, IsDryRun).Run(plan, reporter);
            });
            ShowResults(report, logPath);
        }
        catch (Exception ex)
        {
            ShowFailure(Tr("The run was aborted", "Der Durchlauf wurde abgebrochen"), ex, logPath);
        }
        finally { IsBusy = false; }
        await RefreshAsync(Rows.ToList());
    }

    private string? TryExtra(Tweak tweak)
    {
        try { return tweak.ExtraConfirmation?.Invoke(_pc.System); }
        catch (Exception) { return null; }
    }

    private void ShowResults(RunReport report, string? logPath)
    {
        var order = new[] { TweakStatus.Failed, TweakStatus.RestartRequired, TweakStatus.Success, TweakStatus.WouldChange, TweakStatus.AlreadySet };
        var lines = report.Results.Where(r => order.Contains(r.Status)).OrderBy(r => Array.IndexOf(order, r.Status)).Select(ResultOverlay.Line).ToList();
        var quiet = report.Results.Where(r => !order.Contains(r.Status)).OrderBy(r => r.Status).Select(ResultOverlay.Line).ToList();
        var counts = report.Results.Where(r => order.Contains(r.Status)).GroupBy(r => r.Status).OrderBy(g => Array.IndexOf(order, g.Key)).Select(g => (g.Key, g.Count()) switch
        {
            (TweakStatus.RestartRequired, 1) => Tr("1 set, active after a restart", "1 gesetzt, wirkt nach einem Neustart"),
            (TweakStatus.RestartRequired, var n) => Tr($"{n} set, active after a restart", $"{n} gesetzt, wirken nach einem Neustart"),
            (TweakStatus.AlreadySet, > 1 and var n) => Tr($"{n} were already set", $"{n} waren bereits gesetzt"),
            var (status, n) => $"{n} {status.Text()}",
        });
        var summary = string.Join(", ", counts);
        if (summary.Length == 0) summary = Tr("Nothing changed", "Nichts geändert");
        summary += "." + (report.RestorePointNote is { } note ? " " + note : "");
        Overlay = Result(report.Aborted ? Tr("Cancelled, nothing changed", "Abgebrochen, nichts geändert") : IsDryRun ? Tr("Test run done, nothing changed", "Testlauf fertig, nichts geändert") : Tr("Done", "Fertig"), summary, lines, quiet, report.RestartRequired, logPath);
    }

    private void ShowFailure(string title, Exception ex, string? logPath) => Overlay = Result(title, ex.Message, [], [], false, logPath);

    private ResultOverlay Result(string title, string summary, IReadOnlyList<ResultLine> lines, IReadOnlyList<ResultLine> quiet, bool restart, string? logPath) =>
        new(title, summary, lines, quiet, restart, logPath, new Command(CloseOverlay), new Command(_services.RestartPc),
            new Command(() => { if (logPath is not null) _services.OpenUri(logPath); }));

    private void CloseOverlay()
    {
        if (!IsBusy) Overlay = null;
    }

    private void OpenUndo()
    {
        try
        {
            var sid = _pc.System.User.Sid;
            // Gespeichert ist der Titel in der Sprache von damals.
            var titles = TweakCatalog.ForUndo(_pc.System, _pc.Info, _pc.Gpus).GroupBy(t => t.Id).ToDictionary(g => g.Key, g => g.First().Title);
            var items = new BackupStore(_services.BackupPath).Entries.Where(e => e.UserSid == sid)
                .SelectMany(e => e.Owners.Select(o => (o.TweakId, o.Title, e.Time))).GroupBy(x => x.TweakId)
                .Select(g => new UndoItem(g.Key, titles.GetValueOrDefault(g.Key) ?? g.First().Title, g.Max(x => x.Time))).ToList();
            Overlay = new UndoOverlay(items, ids => _ = UndoAsync(ids), new Command(CloseOverlay));
        }
        catch (Exception ex) { ShowFailure(Tr("The backup can't be read", "Die Sicherung ist nicht lesbar"), ex, null); }
    }

    private async Task UndoAsync(IReadOnlyList<string> ids)
    {
        var progress = new ProgressOverlay { Current = Tr("Restoring the old values.", "Alte Werte werden wiederhergestellt.") };
        Overlay = progress;
        IsBusy = true;
        var pc = _pc;
        string? logPath = null;
        try
        {
            var results = await Task.Run(() =>
            {
                using var log = _services.OpenLog(pc, AccentKey);
                logPath = log.FilePath;
                var catalog = TweakCatalog.ForUndo(pc.System, pc.Info, pc.Gpus);
                return new TweakEngine(pc.System, new BackupStore(_services.BackupPath), this, log.Write).Undo(ids, catalog);
            });
            var restored = results.Count(r => r.Status == UndoStatus.Restored);
            Overlay = Result(Tr("Changes undone", "Rückgängig gemacht"), restored == 1 ? Tr("1 tweak restored.", "1 Tweak zurückgesetzt.") : Tr($"{restored} tweaks restored.", $"{restored} Tweaks zurückgesetzt."),
                results.OrderByDescending(r => r.Status == UndoStatus.Failed).Select(ResultOverlay.Line).ToList(), [], results.Any(r => r.RestartRequired), logPath);
        }
        catch (Exception ex) { ShowFailure(Tr("Undoing was aborted", "Rückgängig machen wurde abgebrochen"), ex, logPath); }
        finally { IsBusy = false; }
        await RefreshAsync(Rows.ToList());
    }

    private async Task TechToolAsync()
    {
        IsBusy = true;
        try
        {
            await _services.RunTechTool();
        }
        catch (Exception ex) { ShowFailure(Tr("The Tech Tool could not be opened", "Das Tech Tool ließ sich nicht öffnen"), ex, null); }
        finally { IsBusy = false; }
        await RefreshAsync(Rows.ToList());
    }

    private async Task<bool> Ask(QuestionOverlay question)
    {
        var before = Overlay;
        Overlay = question;
        var answer = await question.Answer;
        Overlay = before;
        return answer;
    }

    // Rückfragen aus dem Hintergrund-Thread

    private bool AskFromWorker(Func<QuestionOverlay> create) => _dispatcher.Invoke(() => Ask(create())).GetAwaiter().GetResult();

    bool IInteraction.ContinueWithoutRestorePoint(string reason) => AskFromWorker(() => new QuestionOverlay(Tr("Can't create a restore point", "Kein Wiederherstellungspunkt möglich"),
        reason + "\n\n" + Tr("The program's own backup still works, so you can still undo everything. Continue without a restore point?",
            "Die eigene Sicherung des Programms funktioniert trotzdem. Rückgängig machen geht also weiter. Ohne Wiederherstellungspunkt fortfahren?"), Tr("Continue", "Fortfahren"), Tr("Cancel", "Abbrechen")));

    bool IInteraction.KeepChange(Tweak tweak, string question) => AskFromWorker(() => new QuestionOverlay(tweak.Title, question, Tr("Keep", "Behalten"), Tr("Revert", "Zurückstellen"), null, 15));

    bool IInteraction.OverwriteUserChange(string title) => AskFromWorker(() => new QuestionOverlay(title,
        Tr("This setting was changed again after the tweak. Restore it to how it was before the tweak anyway?",
            "Diese Einstellung wurde nach dem Tweak noch einmal geändert. Trotzdem auf den Stand von vor dem Tweak zurücksetzen?"), Tr("Restore", "Zurücksetzen"), Tr("Leave as is", "So lassen")));
}
