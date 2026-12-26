namespace GamingTweaker.Core.Platform.Real;

public sealed class RealSystem : ISystem
{
    public RealSystem(bool readOnly, INvidiaSettings? nvidia = null, IAmdSettings? amd = null)
    {
        var guard = new WriteGuard(readOnly);
        var user = InteractiveUser.Detect();
        User = user;
        Registry = new RealRegistry(guard, user.Sid);
        Services = new RealServices(guard);
        Power = new RealPower(guard);
        Ui = new RealUiEffects(guard);
        Displays = new RealDisplays(guard);
        Bluetooth = new RealBluetooth(guard);
        Network = new RealNetwork(guard);
        Boot = new RealBootConfig(guard);
        Files = new RealFiles(guard);
        WindowsUpdate = new RealWindowsUpdate(guard);
        RestorePoints = new RealRestorePoints(guard);
        Nvidia = nvidia ?? new NoNvidia();
        Amd = amd ?? new NoAmd();
    }

    public IUserContext User { get; }
    public IRegistry Registry { get; }
    public IServiceManager Services { get; }
    public IPowerSettings Power { get; }
    public IUiEffects Ui { get; }
    public IDisplays Displays { get; }
    public IBluetooth Bluetooth { get; }
    public INetworkAdapters Network { get; }
    public IBootConfig Boot { get; }
    public IFiles Files { get; }
    public IWindowsUpdateSource WindowsUpdate { get; }
    public IRestorePoints RestorePoints { get; }
    public INvidiaSettings Nvidia { get; }
    public IAmdSettings Amd { get; }
}

public sealed class NoNvidia : INvidiaSettings
{
    private static InvalidOperationException Gone => new(Tr("No Nvidia interface is available.", "Keine Nvidia-Schnittstelle vorhanden."));
    public string? Unavailable => Gone.Message;
    public DriverSetting? Get(uint id) => throw Gone;
    public void SetDword(uint id, uint value) => throw Gone;
    public void SetText(uint id, string value) => throw Gone;
    public void RestoreDefault(uint id) => throw Gone;
    public IReadOnlyList<string> AvailableValues(uint id) => [];
    public string? DefaultValue(uint id) => null;
}

public sealed class NoAmd : IAmdSettings
{
    private static InvalidOperationException Gone => new(Tr("No AMD interface is available.", "Keine AMD-Schnittstelle vorhanden."));
    public string? Unavailable => Gone.Message;
    public (int Mode, int Level)? Tessellation => null;
    public void SetTessellation(int mode, int level) => throw Gone;
    public (bool Enabled, int Level)? AntiLag => null;
    public void SetAntiLag(bool enabled, int level) => throw Gone;
}
