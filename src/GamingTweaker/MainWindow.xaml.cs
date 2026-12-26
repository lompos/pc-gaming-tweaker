using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;
using GamingTweaker.Core;
using GamingTweaker.Core.Model;
using GamingTweaker.ViewModels;

namespace GamingTweaker;

public partial class MainWindow : Window
{
    private readonly MainViewModel _vm;

    public MainWindow(MainViewModel vm)
    {
        InitializeComponent();
        // Auf kleinen oder stark vergrößerten Bildschirmen lägen sonst Knöpfe außerhalb des Bildes.
        (Width, Height) = (Math.Min(Width, SystemParameters.WorkArea.Width), Math.Min(Height, SystemParameters.WorkArea.Height));
        DataContext = _vm = vm;
        vm.PropertyChanged += OnChanged;
        Closing += (_, e) =>
        {
            // Mitten im Schreiben schließen kann einen Tweak halb gesetzt zurücklassen. Verhindern darf es das Fenster nicht, sonst hängt man bei einem Problem fest.
            if (vm.IsBusy && vm.Overlay is ProgressOverlay or QuestionOverlay { Countdown.Length: > 0 })
                e.Cancel = MessageBox.Show(this, Tr("Settings are being changed right now. If you close the program, a tweak may be left half applied. The old values are backed up.\n\nClose anyway?",
                        "Es werden gerade Einstellungen geändert. Beim Schließen kann ein Tweak halb gesetzt bleiben. Die alten Werte sind gesichert.\n\nTrotzdem schließen?"),
                    Title, MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) != MessageBoxResult.Yes;
        };
        Activated += async (_, _) => await vm.RefreshWhenBackAsync();
        SourceInitialized += (_, _) => PaintTitleBar();
        ApplyMode();
        ApplyLanguage();
        ApplyPage();
    }

    private void OnChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(MainViewModel.Mode): ApplyMode(); break;
            case nameof(MainViewModel.Page): ApplyPage(); break;
            case nameof(MainViewModel.Overlay):
                // Tastatur und Vorleseprogramme sollen bei der Rückfrage landen, nicht dahinter.
                Main.IsEnabled = _vm.Overlay is null;
                if (_vm.Overlay is not null) Dispatcher.BeginInvoke(DispatcherPriority.Input, () => OverlayHost.MoveFocus(new TraversalRequest(FocusNavigationDirection.First)));
                break;
        }
    }

    private void OnModeChosen(object sender, RoutedEventArgs e)
    {
        _vm.Mode = (GpuMode)((RadioButton)sender).Tag;
        ApplyMode();
    }

    private void OnLanguageChosen(object sender, RoutedEventArgs e)
    {
        _vm.Language = (Language)((RadioButton)sender).Tag;
        ApplyLanguage();
    }

    private void ApplyLanguage()
    {
        EnglishChoice.IsChecked = _vm.Language == Core.Language.English;
        GermanChoice.IsChecked = _vm.Language == Core.Language.German;
        // Damit Vorleseprogramme die richtige Stimme nehmen.
        Language = XmlLanguage.GetLanguage(_vm.Language == Core.Language.German ? "de-DE" : "en-US");
    }

    private void ApplyMode()
    {
        NvidiaMode.IsChecked = _vm.Mode == GpuMode.Nvidia;
        AmdMode.IsChecked = _vm.Mode == GpuMode.Amd;
        GeneralMode.IsChecked = _vm.Mode == GpuMode.GeneralOnly;
        Resources["Accent"] = FindResource("Accent." + _vm.AccentKey);
        Resources["OnAccent"] = FindResource("OnAccent." + _vm.AccentKey);
    }

    private void ApplyPage()
    {
        static Visibility If(bool yes) => yes ? Visibility.Visible : Visibility.Collapsed;
        ListPage.Visibility = If(_vm.Page is PageKind.Tweaks or PageKind.Startup);
        RecommendedButton.Visibility = If(_vm.Page != PageKind.Startup);
        StartupIntro.Visibility = If(_vm.Page == PageKind.Startup);
        HintPage.Visibility = If(_vm.Page == PageKind.Hints);
        ToolPage.Visibility = If(_vm.Page == PageKind.TechTool);
        Scroller.ScrollToTop();
    }

    private void PaintTitleBar()
    {
        var handle = new WindowInteropHelper(this).Handle;
        var color = ((SolidColorBrush)FindResource("Panel")).Color;
        var dark = color.R < 128 ? 1 : 0;
        var caption = color.R | (color.G << 8) | (color.B << 16);
        _ = DwmSetWindowAttribute(handle, 20, ref dark, 4);
        _ = DwmSetWindowAttribute(handle, 35, ref caption, 4);
    }

    [DllImport("dwmapi.dll")] private static extern int DwmSetWindowAttribute(nint window, int attribute, ref int value, int size);
}
