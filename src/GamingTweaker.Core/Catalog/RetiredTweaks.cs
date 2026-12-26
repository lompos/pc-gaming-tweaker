using GamingTweaker.Core.Actions;
using GamingTweaker.Core.Hardware;
using GamingTweaker.Core.Model;
using GamingTweaker.Core.Platform;
using static GamingTweaker.Core.Catalog.Common;

namespace GamingTweaker.Core.Catalog;

/// <summary>
/// Was Version 0.1.0 noch setzen konnte und heute fehlt. Diese Einträge erscheinen nirgends in der Liste,
/// damit lassen sich aber alte Sicherungen weiter zurücknehmen.
/// </summary>
internal static class RetiredTweaks
{
    private const string PowerSettings = @"SYSTEM\CurrentControlSet\Control\Power\PowerSettings";

    public static IEnumerable<Tweak> All(IReadOnlyList<GpuInfo> gpus)
    {
        yield return Old("A7", Tr("Reduce visual effects", "Visuelle Effekte reduzieren"), new UiEffectAction(UiEffect.DragFullWindows, true), new UiEffectAction(UiEffect.FontSmoothing, true));
        yield return Old("A11", Tr("Turn off Dynamic Lighting", "Dynamische Beleuchtung aus"), User(@"Software\Microsoft\Lighting", "ControlledByForegroundApp", 0));
        yield return Old("A14", Tr("Turn off data collection switches", "Datenschutz-Schalter aus"), User(@"Software\Microsoft\Siuf\Rules", "PeriodInNanoSeconds", 0));
        yield return Old("W11", Tr("Turn off Wi-Fi Sense", "Wi-Fi Sense aus"), Machine(@"SOFTWARE\Microsoft\wcmsvc\wifinetworkmanager\config", "AutoConnectAllowedOEM", 0));
        yield return Old("W35", Tr("Hibernation as default (laptop)", "Ruhezustand als Standard (Laptop)"),
            Machine($@"{PowerSettings}\238C9FA8-0AAD-41ED-83F4-97BE242C8F20\7bc4a2f9-d8fc-4469-b07b-33eb785aaca0", "Attributes", 2),
            Machine($@"{PowerSettings}\abfc2519-3608-4c2a-94ea-171b0ed546ab\94ac6d29-73ce-41a6-809f-6363ba21b47e", "Attributes", 2));
        yield return Old("W34", Tr("Turn off HomeGroup", "Heimnetzgruppe aus"), new ServiceStartAction("HomeGroupListener", ServiceStart.Manual), new ServiceStartAction("HomeGroupProvider", ServiceStart.Manual));
        yield return Old("W22", Tr("Turn off fullscreen optimizations", "Vollbildoptimierung aus"), User(@"System\GameConfigStore", "GameDVR_DXGIHonorFSEWindowsCompatible", 1));
        yield return Old("R4", Tr("Turn on Surface Format Optimization", "Oberflächenformat-Optimierung an"), gpus.Where(g => g.ClassKey is not null)
            .Select(g => (ITweakAction)RegistryAction.Binary(RegistryRoot.Machine, $@"{g.ClassKey}\UMD", "SurfaceFormatReplacements", 0x31, 0x00)).ToArray());
        yield return Old("N2", Tr("Shader Cache Size: 10 GB", "Shader-Cache 10 GB"), NvidiaSettingAction.Dword(0x00AC8497, 0x2800));
    }

    private static Tweak Old(string id, string title, params ITweakAction[] actions) => new()
    {
        Id = id, Title = title, Category = TweakCategory.Windows, Rating = Rating.NotRecommended, Description = Tr("Kept only so it can be undone.", "Nur noch zum Zurücknehmen."), Actions = actions,
    };
}
