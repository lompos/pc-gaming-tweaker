using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Security.Principal;
using System.Text.Json;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using GamingTweaker.Core;
using GamingTweaker.Core.Hardware;
using GamingTweaker.Core.Platform;
using GamingTweaker.Services;
using GamingTweaker.ViewModels;

namespace GamingTweaker;

public partial class App : Application
{
    private const string Name = "PC Gaming Tweaker";
    private Mutex? _single;

    [STAThread]
    public static void Main(string[] args)
    {
        var app = new App();
        app.InitializeComponent();
        app.Startup += async (_, _) => await app.OpenAsync(args);
        app.Run();
    }

    private async Task OpenAsync(string[] args)
    {
        Translation.Current = Argument(args, "--language") switch { "de" => Core.Language.German, "en" => Core.Language.English, _ => RealAppServices.LoadLanguage() };
        var report = Argument(args, "--report");
        var picture = Argument(args, "--screenshot");
        var dryRun = args.Contains("--test-mode") || report is not null || picture is not null;

        DispatcherUnhandledException += (_, e) =>
        {
            e.Handled = true;
            if (report is not null || picture is not null) Fail(e.Exception);
            else MessageBox.Show(Tr("Unexpected error:\n\n", "Unerwarteter Fehler:\n\n") + e.Exception.Message, Name, MessageBoxButton.OK, MessageBoxImage.Error);
        };

        try
        {
            if (Environment.OSVersion.Version.Build < 22000)
            {
                MessageBox.Show(Tr("This program needs Windows 11.", "Dieses Programm braucht Windows 11."), Name, MessageBoxButton.OK, MessageBoxImage.Information);
                Shutdown(2);
                return;
            }
            if (!dryRun && !IsAdmin())
            {
                if (Elevate(args)) { Shutdown(); return; }
                if (MessageBox.Show(Tr("Without administrator rights the program can't change anything.\n\nDo you want to open it in test mode? You can see everything there, but nothing will be changed.",
                        "Ohne Adminrechte kann das Programm nichts ändern.\n\nMöchtest du es im Testmodus öffnen? Dort siehst du alles, aber es wird nichts geändert."),
                        Name, MessageBoxButton.YesNo, MessageBoxImage.Information) != MessageBoxResult.Yes) { Shutdown(); return; }
                dryRun = true;
            }
            if (!dryRun)
            {
                // Zwei Fenster gleichzeitig könnten sich die Sicherung gegenseitig überschreiben.
                _single = new Mutex(true, @"Global\PC-Gaming-Tweaker", out var first);
                if (!first)
                {
                    MessageBox.Show(Tr("The program is already open.", "Das Programm ist schon geöffnet."), Name, MessageBoxButton.OK, MessageBoxImage.Information);
                    Shutdown();
                    return;
                }
            }

            // Der Bericht für automatische Tests läuft, ohne jemanden am Bildschirm zu stören.
            var quiet = report is not null || picture is not null;
            var splash = new SplashWindow();
            if (!quiet) splash.Show();
            var services = new RealAppServices(dryRun);
            var pc = await Task.Run(services.Probe);
            UseTheme(PrefersLight(pc.System));

            var vm = new MainViewModel(services, pc);
            var window = new MainWindow(vm);
            if (quiet) (window.WindowStartupLocation, window.Left, window.Top, window.ShowInTaskbar, window.ShowActivated) = (WindowStartupLocation.Manual, -8000, 0, false, false);
            MainWindow = window;
            window.Closed += (_, _) => Shutdown();
            window.Show();
            splash.Close();
            await vm.Ready;

            if (!quiet) return;
            await Dispatcher.InvokeAsync(() => { }, DispatcherPriority.ApplicationIdle);
            if (picture is not null) SavePicture(window, picture);
            if (report is not null) WriteReport(report, vm, pc);
            Shutdown();
        }
        catch (Exception ex)
        {
            if (report is not null || picture is not null) { Fail(ex); return; }
            MessageBox.Show(Tr("The program could not start:\n\n", "Das Programm konnte nicht starten:\n\n") + ex.Message, Name, MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown(1);
        }
    }

    private void Fail(Exception ex)
    {
        Console.Error.WriteLine(ex);
        File.WriteAllText(Path.Combine(Path.GetTempPath(), "pc-gaming-tweaker-error.txt"), ex.ToString());
        Shutdown(1);
    }

    private static string? Argument(string[] args, string name) => Array.IndexOf(args, name) is >= 0 and var i && i + 1 < args.Length ? args[i + 1] : null;

    private static bool IsAdmin()
    {
        using var identity = WindowsIdentity.GetCurrent();
        return new WindowsPrincipal(identity).IsInRole(WindowsBuiltInRole.Administrator);
    }

    /// <summary>Startet sich mit Adminrechten neu. false, wenn die Abfrage abgelehnt wurde.</summary>
    private static bool Elevate(string[] args)
    {
        try
        {
            var info = new ProcessStartInfo(Environment.ProcessPath!) { UseShellExecute = true, Verb = "runas" };
            foreach (var arg in args) info.ArgumentList.Add(arg);
            using var process = Process.Start(info);
            return true;
        }
        catch (Win32Exception ex) when (ex.NativeErrorCode == 1223) { return false; }
    }

    public static bool PrefersLight(ISystem system) =>
        system.Registry.Get(RegistryRoot.User, @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "AppsUseLightTheme")?.Value is not 0;

    public static void UseTheme(bool light) =>
        Current.Resources.MergedDictionaries[0] = new ResourceDictionary { Source = new Uri($"pack://application:,,,/PC-Gaming-Tweaker;component/Themes/{(light ? "Light" : "Dark")}.xaml") };

    public static void SavePicture(Window window, string path)
    {
        var root = (FrameworkElement)window.Content;
        const double scale = 1.5;
        var image = new RenderTargetBitmap((int)(root.ActualWidth * scale), (int)(root.ActualHeight * scale), 96 * scale, 96 * scale, PixelFormats.Pbgra32);
        var visual = new DrawingVisual();
        using (var draw = visual.RenderOpen())
        {
            var area = new Rect(0, 0, root.ActualWidth, root.ActualHeight);
            draw.DrawRectangle(window.Background, null, area);
            draw.DrawRectangle(new VisualBrush(root) { Stretch = Stretch.None, AlignmentX = AlignmentX.Left, AlignmentY = AlignmentY.Top }, null, area);
        }
        image.Render(visual);
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(image));
        using var file = File.Create(path);
        encoder.Save(file);
    }

    private static void WriteReport(string path, MainViewModel vm, PcState pc) => File.WriteAllText(path, JsonSerializer.Serialize(new
    {
        Version = typeof(App).Assembly.GetName().Version?.ToString(3),
        System = pc.Info.BuildText, pc.Info.IsLaptop, pc.Info.CpuName, Mode = vm.Mode?.ToString(), vm.Notice,
        Gpus = pc.Gpus.Select(g => new { g.Name, State = g.StateText, Kind = g.Kind.ToString() }),
        Tweaks = vm.Rows.Select(r => new { r.Tweak.Id, r.Title, State = r.StateText, r.StateHelp, Rating = r.Rating.ToString(), Scope = r.Tweak.Scope.ToString(), r.IsAntiCheat, r.IsAvailable, r.IsChecked }),
        Presets = vm.Presets.Select(p => new { Name = p.Preset.ToString(), p.Count }),
        Hints = vm.Hints.Select(h => new { h.Id, h.Status }),
    }, new JsonSerializerOptions { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));
}
