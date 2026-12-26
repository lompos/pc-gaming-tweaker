using Windows.Devices.Radios;

namespace GamingTweaker.Core.Platform.Real;

public sealed class RealBluetooth(WriteGuard guard) : IBluetooth
{
    private static Radio? Find() => Task.Run(async () =>
        (await Radio.GetRadiosAsync()).FirstOrDefault(r => r.Kind == RadioKind.Bluetooth)).GetAwaiter().GetResult();

    public bool? IsOn => Find() is { State: not RadioState.Unknown and not RadioState.Disabled } radio ? radio.State == RadioState.On : null;

    public void Set(bool on)
    {
        guard.Demand();
        var radio = Find() ?? throw new InvalidOperationException(Tr("No Bluetooth device found.", "Kein Bluetooth gefunden."));
        var answer = Task.Run(async () =>
        {
            await Radio.RequestAccessAsync();
            return await radio.SetStateAsync(on ? RadioState.On : RadioState.Off);
        }).GetAwaiter().GetResult();
        if (answer != RadioAccessStatus.Allowed) throw new InvalidOperationException(Tr($"Windows does not allow you to switch it ({answer}).", $"Windows erlaubt das Umschalten nicht ({answer})."));
    }

    /// <summary>Maus oder Tastatur über Bluetooth: klassisch (1124) oder Low Energy (1812).</summary>
    public bool HasInputDevices => Wmi.Query(
        "SELECT DeviceID FROM Win32_PnPEntity WHERE Present = TRUE AND (PNPClass = 'Mouse' OR PNPClass = 'Keyboard')",
        r => (string)r["DeviceID"]).Any(id => id.Contains("{00001124-", StringComparison.OrdinalIgnoreCase) || id.Contains("{00001812-", StringComparison.OrdinalIgnoreCase));
}
