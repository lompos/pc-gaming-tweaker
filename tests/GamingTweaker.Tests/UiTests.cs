using System.IO;
using System.Windows;
using System.Windows.Threading;
using GamingTweaker.Core;
using GamingTweaker.Core.Hardware;
using GamingTweaker.Core.Model;
using GamingTweaker.Core.Platform;
using GamingTweaker.Services;
using GamingTweaker.Tests.Fakes;
using GamingTweaker.ViewModels;

namespace GamingTweaker.Tests;

/// <summary>Die Oberfläche mit Schein-Windows. Bilder landen in TWEAKER_BILDER, wenn die Variable gesetzt ist.</summary>
public sealed class UiTests : IDisposable
{
    private static readonly GpuInfo Bare = GpuInfo.From(new(@"PCI\VEN_10DE&DEV_2786", "Microsoft Basic Display Adapter", "Microsoft", "BasicDisplay", 0, null, null, null));
    private readonly string _dir = Directory.CreateTempSubdirectory("gt-ui").FullName;
    private readonly FakeSystem _sys = new();
    public void Dispose()
    {
        Translation.Current = Language.English;
        Directory.Delete(_dir, true);
    }

    public UiTests()
    {
        foreach (var id in new uint[] { 0x00A879CF, 0x007BA09E, 0x00CE2691, 0x107D639D, 0x1057EB71, 0x00E73211 }) _sys.Nvidia.Available[id] = ["0", "1"];
        _sys.Registry.Seed(RegistryRoot.User, @"Software\AMD\CN", "x", 1);
        _sys.Registry.Seed(RegistryRoot.User, @"Software\Microsoft\Windows\CurrentVersion\Run", "Discord", @"C:\Discord\Update.exe --processStart Discord.exe", Microsoft.Win32.RegistryValueKind.String);
        _sys.Registry.Seed(RegistryRoot.User, @"Software\Microsoft\Windows\CurrentVersion\Run", "Steam", @"C:\Steam\steam.exe -silent", Microsoft.Win32.RegistryValueKind.String);
    }

    private FakeAppServices Services(bool dryRun = false, params GpuInfo[] gpus) =>
        new(new PcState(_sys, new SystemInfo(false, "AMD Ryzen 7 7700X", 8, 16, 26200, 9999, "Windows 11 Pro", [], false), gpus.Length == 0 ? [DriverTweakTests.Rtx] : gpus, null), _dir) { DryRun = dryRun };

    private static async Task<MainViewModel> Open(FakeAppServices services)
    {
        var vm = new MainViewModel(services, services.Pc);
        await vm.Ready;
        return vm;
    }

    private static async Task<ResultOverlay> Answer(MainViewModel vm, bool yes = true)
    {
        while (true)
        {
            await UiThread.Until(() => vm.Overlay is QuestionOverlay or ResultOverlay && !(vm.Overlay is ResultOverlay && vm.IsBusy));
            if (vm.Overlay is ResultOverlay done) return done;
            var question = (QuestionOverlay)vm.Overlay!;
            (yes ? question.YesCommand : question.NoCommand).Execute(null);
            await UiThread.Until(() => vm.Overlay != question);
        }
    }

    private static void SelectAll(MainViewModel vm) => vm.Presets.Single(p => p.Preset == Preset.All).Select.Execute(null);

    [Fact]
    public Task Opens_WithRecommendedAndTestedTweaksOnly() => UiThread.Run(async () =>
    {
        var vm = await Open(Services());
        Assert.Equal(GpuMode.Nvidia, vm.Mode);
        Assert.Null(vm.Notice);
        Assert.NotEqual(0, vm.SelectedCount);
        Assert.All(vm.Rows.Where(r => r.IsChecked), r => Assert.True(r is { Rating: Rating.Recommended, IsUntested: false, IsAvailable: true }));
    });

    [Fact]
    public Task All_SelectsEverythingPossible_AndNoneClears() => UiThread.Run(async () =>
    {
        var vm = await Open(Services());
        SelectAll(vm);
        Assert.All(vm.Rows, r => Assert.Equal(r.IsAvailable, r.IsChecked));
        vm.SelectNone.Execute(null);
        Assert.Equal((0, "Nothing selected", false), (vm.SelectedCount, vm.SelectedText, vm.Start.CanExecute(null)));
    });

    [Fact]
    public Task SelectSection_ActsOnTheOpenPageOnly() => UiThread.Run(async () =>
    {
        var vm = await Open(Services());
        vm.SelectNone.Execute(null);
        vm.SelectedNav = vm.Nav.Single(n => n.Page == PageKind.Startup);
        Assert.True(vm.IsSection);
        vm.SelectSection.Execute(null);
        Assert.Equal(["Discord", "Steam"], vm.Rows.Where(r => r.IsChecked).Select(r => r.Title).Order());
        vm.SelectedNav = vm.Nav[0];
        vm.SelectNone.Execute(null);
        Assert.Equal(0, vm.SelectedCount);
    });

    [Fact]
    public Task List_KeepsCatalogOrderInsideEachGroup() => UiThread.Run(async () =>
    {
        var vm = await Open(Services());
        for (var i = 0; i < 3; i++)
        {
            vm.View.Refresh();
            var shown = vm.View.Cast<TweakRow>().ToList();
            Assert.Equal(shown.OrderBy(r => r.Group).ThenBy(r => vm.Rows.IndexOf(r)), shown);
        }
    });

    [Fact]
    public Task SwitchingMode_SwapsBrandAndWarnsOnMismatch() => UiThread.Run(async () =>
    {
        var vm = await Open(Services());
        vm.Mode = GpuMode.Amd;
        await vm.Ready;
        Assert.DoesNotContain(vm.Rows, r => r.Tweak.Scope == TweakScope.Nvidia);
        Assert.True(vm.HasNotice);
        Assert.All(vm.Rows.Where(r => r.Tweak.Scope == TweakScope.Amd), r => Assert.False(r.IsAvailable));
    });

    [Fact]
    public Task MissingDriver_StillOpens_WithNoticeAndLink() => UiThread.Run(async () =>
    {
        var services = Services(false, Bare);
        var vm = await Open(services);
        Assert.Contains("No graphics driver is installed", vm.Notice);
        Assert.All(vm.Rows.Where(r => r.Tweak.Scope == TweakScope.Nvidia), r => Assert.Equal("Graphics driver not installed", r.StateText));
        vm.OpenDriverPage.Execute(null);
        Assert.Contains("nvidia.com", Assert.Single(services.Opened));

        services.Pc = services.Pc with { Gpus = [DriverTweakTests.Rtx] };
        vm.Recheck.Execute(null);
        await UiThread.Until(() => vm.Notice is null && !vm.IsBusy);
        Assert.Contains(vm.Rows, r => r.Tweak.Scope == TweakScope.Nvidia && r.IsAvailable);
    });

    [Fact]
    public Task NoGraphicsCard_OpensAndAsksForAMode() => UiThread.Run(async () =>
    {
        var services = Services();
        services.Pc = services.Pc with { Gpus = [] };
        var vm = await Open(services);
        Assert.NotEmpty(vm.Rows);
        Assert.True(vm.HasNotice);
    });

    [Fact]
    public Task Run_ShowsResults_ThenSecondRunSaysAlreadySet_ThenUndoRestores() => UiThread.Run(async () =>
    {
        var before = _sys.Registry.Dump();
        var services = Services();
        var vm = await Open(services);
        vm.Start.Execute(null);
        var first = await Answer(vm);
        Assert.Equal("Done", first.Title);
        Assert.DoesNotContain(first.Lines, l => l.Tone == "Bad");
        Assert.Equal(first.Lines.Any(l => l.Tone == "Warn"), first.OfferRestart);
        Assert.Equal(0, services.Restarts);
        Assert.NotEmpty(services.Log);
        first.Close.Execute(null);

        await UiThread.Until(() => vm.Rows.Where(r => r.IsChecked).All(r => r.IsApplied));
        vm.Start.Execute(null);
        var second = await Answer(vm);
        Assert.All(second.Lines, l => Assert.Equal("was already set", l.Status));
        second.Close.Execute(null);

        vm.ShowUndo.Execute(null);
        var undo = Assert.IsType<UndoOverlay>(vm.Overlay);
        undo.SelectAll.Execute(null);
        undo.Undo.Execute(null);
        Assert.DoesNotContain((await Answer(vm)).Lines, l => l.Tone == "Bad");
        Assert.Equal(before, _sys.Registry.Dump());
    });

    /// <summary>Bildschirmleser und Sprachsteuerung lösen keine Mausereignisse aus. Die Knöpfe müssen trotzdem frei werden.</summary>
    [Fact]
    public Task Buttons_FollowTheSelection_WithoutMouseOrKeyboard() => UiThread.Run(async () =>
    {
        var vm = await Open(Services());
        vm.SelectNone.Execute(null);
        Assert.True(await Notices(vm.Start, () => SelectAll(vm)));
        var undo = new UndoOverlay([new UndoItem("A", "A", DateTimeOffset.Now)], _ => { }, new Command(() => { }));
        Assert.True(await Notices(undo.Undo, () => undo.SelectAll.Execute(null)));

        static async Task<bool> Notices(Command command, Action act)
        {
            await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
            var noticed = false;
            EventHandler handler = (_, _) => noticed = true;
            command.CanExecuteChanged += handler;
            act();
            await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
            command.CanExecuteChanged -= handler;
            return noticed && command.CanExecute(null);
        }
    });

    [Fact]
    public Task DryRun_ChangesNothing() => UiThread.Run(async () =>
    {
        var before = _sys.Registry.Dump();
        var vm = await Open(Services(dryRun: true));
        SelectAll(vm);
        vm.Start.Execute(null);
        Assert.Contains("nothing changed", (await Answer(vm)).Title);
        Assert.Equal((before, 0), (_sys.Registry.Dump(), _sys.Registry.Writes));
        Assert.False(vm.OpenTechTool.CanExecute(null));
    });

    [Fact]
    public Task Cancelling_ChangesNothing() => UiThread.Run(async () =>
    {
        var vm = await Open(Services());
        vm.Start.Execute(null);
        await UiThread.Until(() => vm.Overlay is QuestionOverlay);
        ((QuestionOverlay)vm.Overlay!).NoCommand.Execute(null);
        await UiThread.Until(() => !vm.HasOverlay);
        Assert.Equal(0, _sys.Registry.Writes);
    });

    [Fact]
    public Task AntiCheatInStartup_IsMarked() => UiThread.Run(async () =>
    {
        _sys.Registry.Seed(RegistryRoot.Machine, @"Software\Microsoft\Windows\CurrentVersion\Run", "Riot Vanguard", @"C:\Program Files\Riot Vanguard\vgtray.exe", Microsoft.Win32.RegistryValueKind.String);
        var vm = await Open(Services());
        Assert.True(vm.Rows.Single(r => r.Title == "Riot Vanguard").IsAntiCheat);
        Assert.False(vm.Rows.Single(r => r.Title == "Steam").IsAntiCheat);
    });

    [Fact]
    public Task RiskyTweaks_AreListedOneByOneBeforeStart() => UiThread.Run(async () =>
    {
        var vm = await Open(Services());
        SelectAll(vm);
        var risky = vm.Rows.Where(r => r.IsChecked && (r.IsSecurity || r.IsAntiCheat)).ToList();
        Assert.NotEmpty(risky);
        vm.Start.Execute(null);
        await UiThread.Until(() => vm.Overlay is QuestionOverlay);
        var question = (QuestionOverlay)vm.Overlay!;
        Assert.All(risky, r => Assert.Contains(question.Warnings, w => w.StartsWith(r.Title)));
        question.NoCommand.Execute(null);
    });

    [Fact]
    public Task TechTool_WithoutInternet_ExplainsWhy() => UiThread.Run(async () =>
    {
        var services = Services();
        services.TechToolProblem = new InvalidOperationException("Die Seite des Tools ist nicht erreichbar.");
        var vm = await Open(services);
        vm.OpenTechTool.Execute(null);
        Assert.Contains("nicht erreichbar", (await Answer(vm)).Summary);
    });

    [Fact]
    public Task Search_FindsByTitle_AndSaysWhenEmpty() => UiThread.Run(async () =>
    {
        var vm = await Open(Services());
        vm.Search = "v-sync";
        Assert.Contains(vm.View.Cast<TweakRow>(), r => r.Tweak.Id == "N3");
        vm.Search = "gibtesnicht";
        Assert.True(vm.IsListEmpty);
    });

    /// <summary>„Alle“ mit vielen Autostart-Programmen ergibt eine lange Rückfrage. Im kleinsten Fenster müssen die Knöpfe trotzdem im Bild sein.</summary>
    [Theory]
    [InlineData(Language.English)]
    [InlineData(Language.German)]
    public Task SmallestWindow_KeepsTheAnswerButtonsVisible(Language language) => UiThread.Run(async () =>
    {
        Translation.Current = language;
        UiText.Now.Refresh();
        App.UseTheme(false);
        for (var i = 0; i < 40; i++) _sys.Registry.Seed(RegistryRoot.User, @"Software\Microsoft\Windows\CurrentVersion\Run", $"Ein Programm mit Namen {i}", "x.exe", Microsoft.Win32.RegistryValueKind.String);
        var vm = await Open(Services(false, DriverTweakTests.Radeon));
        var window = new MainWindow(vm) { WindowStartupLocation = WindowStartupLocation.Manual, Left = -8000, Top = 0, ShowInTaskbar = false, ShowActivated = false };
        (window.Width, window.Height) = (window.MinWidth, window.MinHeight);
        window.Show();
        SelectAll(vm);
        await Picture("auswahl");
        vm.Start.Execute(null);
        await UiThread.Until(() => vm.Overlay is QuestionOverlay);
        await Picture("frage");
        var root = (FrameworkElement)window.Content;
        var question = (QuestionOverlay)vm.Overlay!;
        foreach (var command in new[] { question.YesCommand, question.NoCommand })
        {
            var button = Buttons(root).Single(b => b.Command == command);
            var area = button.TransformToAncestor(root).TransformBounds(new Rect(button.RenderSize));
            Assert.True(button.ActualHeight > 0 && new Rect(root.RenderSize).Contains(area), $"{button.Content}: {area} in {root.RenderSize}");
        }
        question.NoCommand.Execute(null);
        window.Close();

        async Task Picture(string page)
        {
            await Dispatcher.CurrentDispatcher.InvokeAsync(() => { }, DispatcherPriority.ApplicationIdle);
            App.SavePicture(window, Path.Combine(Environment.GetEnvironmentVariable("TWEAKER_BILDER") ?? _dir, $"klein-{language}-{page}.png"));
        }
        static IEnumerable<System.Windows.Controls.Button> Buttons(DependencyObject from) => Enumerable.Range(0, System.Windows.Media.VisualTreeHelper.GetChildrenCount(from))
            .Select(i => System.Windows.Media.VisualTreeHelper.GetChild(from, i)).SelectMany(c => c is System.Windows.Controls.Button b ? [b] : Buttons(c));
    });

    [Theory]
    [InlineData("nvidia-dunkel-en", false, false, Language.English)]
    [InlineData("nvidia-dunkel-de", false, false, Language.German)]
    [InlineData("amd-hell-en", true, true, Language.English)]
    [InlineData("amd-hell-de", true, true, Language.German)]
    public Task Window_RendersEveryPage(string name, bool light, bool amd, Language language) => UiThread.Run(async () =>
    {
        Translation.Current = language;
        UiText.Now.Refresh();
        App.UseTheme(light);
        var vm = await Open(Services(false, amd ? DriverTweakTests.Radeon : DriverTweakTests.Rtx));
        var window = new MainWindow(vm) { WindowStartupLocation = WindowStartupLocation.Manual, Left = -8000, Top = 0, ShowInTaskbar = false, ShowActivated = false };
        window.Show();
        await Shoot("liste");
        vm.Presets[0].Select.Execute(null);
        await Shoot("empfohlen");
        SelectAll(vm);
        await Shoot("alle");
        foreach (var r in vm.Rows.Where(r => r.Rating != Rating.Recommended).Take(1)) r.IsReasonOpen = true;
        vm.SelectedNav = vm.Nav.Single(n => n.Category == TweakCategory.Graphics);
        await Shoot("grafik");
        vm.SelectedNav = vm.Nav.Single(n => n.Page == PageKind.Startup);
        await Shoot("autostart");
        vm.SelectedNav = vm.Nav.Single(n => n.Page == PageKind.Hints);
        await Shoot("hinweise");
        vm.SelectedNav = vm.Nav.Single(n => n.Page == PageKind.TechTool);
        await Shoot("techtool");
        vm.SelectedNav = vm.Nav[0];
        SelectAll(vm);
        vm.Start.Execute(null);
        await UiThread.Until(() => vm.Overlay is QuestionOverlay);
        await Shoot("frage");
        await Answer(vm);
        await Shoot("ergebnis");
        ((ResultOverlay)vm.Overlay!).Close.Execute(null);
        vm.ShowUndo.Execute(null);
        await Shoot("rueckgaengig");
        ((UndoOverlay)vm.Overlay!).Close.Execute(null);
        vm.ShowAbout.Execute(null);
        Assert.Contains("The MIT License", ((AboutOverlay)vm.Overlay!).Licences);
        await Shoot("ueber");
        window.Close();

        async Task Shoot(string page)
        {
            await Dispatcher.CurrentDispatcher.InvokeAsync(() => { }, DispatcherPriority.ApplicationIdle);
            var folder = Environment.GetEnvironmentVariable("TWEAKER_BILDER") ?? _dir;
            var path = Path.Combine(folder, $"{name}-{page}.png");
            App.SavePicture(window, path);
            Assert.True(new FileInfo(path).Length > 10_000);
        }
    });
}
