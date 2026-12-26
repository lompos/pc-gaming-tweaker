using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Controls;
using GamingTweaker.Core;
using GamingTweaker.Core.Catalog;
using GamingTweaker.Core.Hardware;
using GamingTweaker.Core.Model;
using GamingTweaker.Tests.Fakes;
using GamingTweaker.ViewModels;

// Die gewählte Sprache gilt für das ganze Programm. Tests, die sie umschalten, dürfen anderen nicht dazwischenfunken.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace GamingTweaker.Tests;

public sealed partial class LanguageTests : IDisposable
{
    private readonly string _dir = Directory.CreateTempSubdirectory("gt-lang").FullName;
    private readonly FakeSystem _sys = new();

    public void Dispose()
    {
        Translation.Current = Language.English;
        Directory.Delete(_dir, true);
    }

    [GeneratedRegex(@"[äöüÄÖÜß„‚]|\b(nicht|der|die|das|und|ist|wird|kein|keine|mit|für|auf|aus|ein|eine|oder|wenn|bei|nur)\b", RegexOptions.IgnoreCase)]
    private static partial Regex German();

    /// <summary>Alles, was der Katalog und die Hinweise auf verschiedener Hardware anzeigen können.</summary>
    private List<(string Where, string Text)> Texts()
    {
        var texts = new List<(string, string?)>();
        GpuInfo[] cards = [DriverTweakTests.Rtx, DriverTweakTests.Radeon];
        foreach (var laptop in new[] { false, true })
        foreach (var cpu in new[] { "AMD Ryzen 7 7700X", "AMD Ryzen 9 9950X3D 16-Core Processor" })
        foreach (var mode in Enum.GetValues<GpuMode>())
        {
            var info = new SystemInfo(laptop, cpu, 16, 32, 26200, 100, "Windows 11", [new(3200, 3200)], true);
            foreach (var t in TweakCatalog.Build(_sys, info, mode, cards).Concat(TweakCatalog.ForUndo(_sys, info, cards)))
            {
                texts.AddRange([(t.Id, t.Title), (t.Id, t.Description), (t.Id, t.Warning), (t.Id, t.UntestedNote), (t.Id, t.VerificationNote), (t.Id, t.KeepQuestion), (t.Id, t.WhyNotApplicable(_sys))]);
                foreach (var o in t.Options) texts.AddRange([(t.Id, o.Label), (t.Id, o.Warning)]);
            }
            foreach (var h in Hints.Build(_sys, info, mode, cards, _ => null)) texts.AddRange([(h.Id, h.Title), (h.Id, h.Status), (h.Id, h.Text)]);
        }
        texts.AddRange(typeof(UiText).GetProperties().Where(p => p.PropertyType == typeof(string)).Select(p => (p.Name, (string?)p.GetValue(UiText.Now))));
        texts.AddRange(Enum.GetValues<TweakStatus>().Select(s => (s.ToString(), (string?)s.Text())));
        return texts.Where(t => t.Item2 is not null).Select(t => (t.Item1, t.Item2!)).Distinct().ToList();
    }

    [Fact]
    public void English_IsTheDefault_AndContainsNoGerman()
    {
        Assert.Equal(Language.English, Translation.Current);
        // Der Lizenztext ist in beiden Sprachen englisch. Geprüft werden nur die eigenen Zeilen darin: Einleitung und Überschriften.
        var notices = new AboutOverlay("1.0.0", null!, null!).Licences.ReplaceLineEndings("\n").Split('\n');
        var own = notices.Take(3).Concat(notices.Where((_, i) => i > 0 && notices[i - 1].StartsWith("=====", StringComparison.Ordinal))).Select(l => (Where: "Licences", Text: l));
        var german = Texts().Concat(own).Where(t => German().IsMatch(t.Text)).Select(t => $"{t.Where}: {t.Text}").ToList();
        Assert.True(german.Count == 0, string.Join("\n", german));
    }

    [Fact]
    public void EveryLongText_IsTranslated()
    {
        var english = Texts().Select(t => t.Text).ToHashSet();
        Translation.Current = Language.German;
        // Kurze Titel wie „SystemResponsiveness 10“ dürfen in beiden Sprachen gleich sein, ganze Sätze nicht.
        var same = Texts().Where(t => english.Contains(t.Text) && t.Text.Split(' ').Count(w => w.Any(char.IsLower)) > 3).Select(t => $"{t.Where}: {t.Text}").ToList();
        Assert.True(same.Count == 0, string.Join("\n", same));
    }

    /// <summary>Einen Tippfehler im Namen würde WPF sonst nur stillschweigend als leeren Text zeigen.</summary>
    [Fact]
    public void EveryTextUsedInTheWindow_Exists()
    {
        var dir = AppContext.BaseDirectory;
        while (!File.Exists(Path.Combine(dir, "GamingTweaker.sln"))) dir = Path.GetDirectoryName(dir)!;
        var used = Directory.GetFiles(Path.Combine(dir, "src", "GamingTweaker"), "*.xaml").SelectMany(f => Regex.Matches(File.ReadAllText(f), @"\{vm:Text (\w+)\}")).Select(m => m.Groups[1].Value).ToHashSet();
        Assert.NotEmpty(used);
        Assert.Equal(used.Order(), typeof(UiText).GetProperties().Where(p => p.PropertyType == typeof(string)).Select(p => p.Name).Order());
    }

    [Fact]
    public Task Switching_WorksAtOnce_KeepsTheSelection_AndIsRemembered() => UiThread.Run(async () =>
    {
        var info = new SystemInfo(false, "AMD Ryzen 7 7700X", 8, 16, 26200, 9999, "Windows 11 Pro", [], false);
        var services = new FakeAppServices(new(_sys, info, [DriverTweakTests.Rtx], null), _dir);
        var vm = new MainViewModel(services, services.Pc);
        await vm.Ready;
        var window = new MainWindow(vm) { WindowStartupLocation = System.Windows.WindowStartupLocation.Manual, Left = -8000, Top = 0, ShowInTaskbar = false, ShowActivated = false };
        window.Show();
        try
        {
            vm.SelectNone.Execute(null);
            vm.SelectedNav = vm.Nav.Single(n => n.Category == TweakCategory.Graphics);
            vm.Rows.Single(r => r.Tweak.Id == "A3").IsChecked = true;
            var recheck = Buttons(window).Single(b => b.Command == vm.Recheck);
            Assert.Equal(("Check again", "Graphics", "Start"), (recheck.Content, vm.SelectedNav.Title, vm.StartText));

            vm.Language = Language.German;
            await vm.Ready;
            Assert.Equal(("Erneut prüfen", "Grafik", "Starten"), (recheck.Content, vm.SelectedNav.Title, vm.StartText));
            Assert.Equal("Optimierungen für Fenstermodus an", vm.Rows.Single(r => r.IsChecked).Title);
            Assert.Equal(Language.German, services.SavedLanguage);

            vm.Language = Language.English;
            await vm.Ready;
            Assert.Equal("Check again", recheck.Content);
            Assert.Equal("A3", vm.Rows.Single(r => r.IsChecked).Tweak.Id);
            Assert.DoesNotMatch(German(), vm.Rows.Single(r => r.IsChecked).Title);
            Assert.Equal(Language.English, services.SavedLanguage);
        }
        finally { window.Close(); }
    });

    /// <summary>Bildschirmleser und Sprachsteuerung wählen einen Knopf aus, ohne ihn anzuklicken.</summary>
    [Fact]
    public Task Switches_AlsoWorkWithoutAClick() => UiThread.Run(async () =>
    {
        var info = new SystemInfo(false, "AMD Ryzen 7 7700X", 8, 16, 26200, 9999, "Windows 11 Pro", [], false);
        var services = new FakeAppServices(new(_sys, info, [DriverTweakTests.Rtx], null), _dir);
        var vm = new MainViewModel(services, services.Pc);
        await vm.Ready;
        var window = new MainWindow(vm) { WindowStartupLocation = System.Windows.WindowStartupLocation.Manual, Left = -8000, Top = 0, ShowInTaskbar = false, ShowActivated = false };
        window.Show();
        try
        {
            void Select(string name) => ((ISelectionItemProvider)new RadioButtonAutomationPeer((RadioButton)window.FindName(name))).Select();
            Select("GermanChoice");
            await vm.Ready;
            Assert.Equal((Language.German, Language.German), (vm.Language, services.SavedLanguage));
            Select("AmdMode");
            await vm.Ready;
            Assert.Equal(GpuMode.Amd, vm.Mode);
        }
        finally { window.Close(); }
    });

    private static IEnumerable<Button> Buttons(System.Windows.DependencyObject parent)
    {
        for (var i = 0; i < System.Windows.Media.VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = System.Windows.Media.VisualTreeHelper.GetChild(parent, i);
            if (child is Button button) yield return button;
            foreach (var inner in Buttons(child)) yield return inner;
        }
    }
}
