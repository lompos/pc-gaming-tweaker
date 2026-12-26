using Microsoft.Win32;

namespace GamingTweaker.Core.Platform;

/// <summary>
/// Alle Zugriffe auf Windows. Tests setzen hier ein Schein-System ein; im Testmodus lehnt das echte System jedes Schreiben ab.
/// </summary>
public interface ISystem
{
    IUserContext User { get; }
    IRegistry Registry { get; }
    IServiceManager Services { get; }
    IPowerSettings Power { get; }
    IUiEffects Ui { get; }
    IDisplays Displays { get; }
    IBluetooth Bluetooth { get; }
    INetworkAdapters Network { get; }
    IBootConfig Boot { get; }
    IFiles Files { get; }
    IWindowsUpdateSource WindowsUpdate { get; }
    IRestorePoints RestorePoints { get; }
    INvidiaSettings Nvidia { get; }
    IAmdSettings Amd { get; }
}

public interface IUserContext
{
    /// <summary>SID des angemeldeten Benutzers, nicht unbedingt des Kontos mit den Adminrechten.</summary>
    string Sid { get; }

    /// <summary>Läuft das Programm unter demselben Konto, das auch angemeldet ist?</summary>
    bool IsProcessUser { get; }

    string LocalAppData { get; }
    string RoamingAppData { get; }
}

/// <summary><see cref="User"/> zeigt immer auf den angemeldeten Benutzer. <see cref="NetworkService"/> ist das Konto, unter dem Windows seine Übermittlungsoptimierung laufen lässt. Dort wird nur gelesen.</summary>
public enum RegistryRoot { Machine, User, NetworkService }

public sealed record RegistryData(RegistryValueKind Kind, object Value);

public interface IRegistry
{
    bool KeyExists(RegistryRoot root, string path);
    RegistryData? Get(RegistryRoot root, string path, string name);
    void Set(RegistryRoot root, string path, string name, RegistryData data);
    void DeleteValue(RegistryRoot root, string path, string name);
    void DeleteKeyIfEmpty(RegistryRoot root, string path);
    IReadOnlyList<string> SubKeyNames(RegistryRoot root, string path);
    IReadOnlyList<string> ValueNames(RegistryRoot root, string path);
}

public enum ServiceStart { Automatic = 2, Manual = 3, Disabled = 4 }

public sealed record ServiceInfo(string Name, ServiceStart Start, bool Running, string? Company);

public interface IServiceManager
{
    ServiceInfo? Get(string name);
    void SetStart(string name, ServiceStart start);
    void Stop(string name);
    void Start(string name);
}

public interface IPowerSettings
{
    Guid ActiveScheme { get; }
    IReadOnlyList<Guid> Schemes { get; }
    bool SchemeExists(Guid scheme) => Schemes.Contains(scheme);
    string? SchemeName(Guid scheme);
    void Activate(Guid scheme);
    void Duplicate(Guid source, Guid destination);
    void Delete(Guid scheme);
    uint? ReadIndex(Guid scheme, bool onBattery, Guid subGroup, Guid setting);
    void WriteIndex(Guid scheme, bool onBattery, Guid subGroup, Guid setting, uint value);
    bool HibernateEnabled { get; }
    void SetHibernate(bool enabled);
}

public enum UiEffect
{
    ClientAreaAnimation, WindowAnimation, MenuAnimation, ToolTipAnimation, SelectionFade,
    CursorShadow, DropShadow, ComboBoxAnimation, ListBoxSmoothScrolling, DragFullWindows, FontSmoothing,
}

public readonly record struct MouseAcceleration(int Threshold1, int Threshold2, int Speed);

public interface IUiEffects
{
    bool Get(UiEffect effect);
    void Set(UiEffect effect, bool on);
    MouseAcceleration Mouse { get; set; }
}

public sealed record DisplayMode(string Device, string FriendlyName, int Width, int Height, int BitsPerPixel, int Hertz, int MaxHertz);

/// <param name="Supported">Karte und Treiber beherrschen es.</param>
/// <param name="Running">So arbeitet Windows seit dem letzten Start wirklich.</param>
public sealed record HardwareScheduling(bool Supported, bool Running);

public interface IDisplays
{
    /// <summary>null, wenn Windows darüber keine Auskunft gibt.</summary>
    HardwareScheduling? Scheduling { get; }
    IReadOnlyList<DisplayMode> Current();
    void SetHertz(string device, int hertz);
}

public interface IBluetooth
{
    /// <summary>null, wenn kein Bluetooth-Funkmodul vorhanden ist.</summary>
    bool? IsOn { get; }
    void Set(bool on);
    bool HasInputDevices { get; }
}

/// <param name="ClassKey">Pfad des Treiberschlüssels unter HKLM.</param>
public sealed record NetworkAdapter(string Id, string Description, string ClassKey);

public interface INetworkAdapters
{
    IReadOnlyList<NetworkAdapter> Physical();
    void Restart(string id);
}

public interface IBootConfig
{
    string? Get(string element);
    void Set(string element, string value);
    void Delete(string element);
}

public interface IFiles
{
    bool Exists(string path);
    IReadOnlyList<string> List(string directory);
    string ReadText(string path);
    void WriteText(string path, string content);
}

public interface IWindowsUpdateSource
{
    bool MicrosoftUpdateRegistered { get; }
    void SetMicrosoftUpdate(bool registered);
}

public interface IRestorePoints
{
    /// <summary>Legt einen Punkt an und prüft, dass er wirklich entstanden ist. Wirft sonst mit verständlichem Grund.</summary>
    void Create(string description);
}

/// <param name="UserSet">false, wenn der Treiber nur seinen eigenen Standard meldet.</param>
public sealed record DriverSetting(string Value, bool UserSet);

public interface INvidiaSettings
{
    /// <summary>null, wenn die Schnittstelle antwortet, sonst der Grund.</summary>
    string? Unavailable { get; }
    DriverSetting? Get(uint id);
    void SetDword(uint id, uint value);
    void SetText(uint id, string value);
    void RestoreDefault(uint id);
    IReadOnlyList<string> AvailableValues(uint id);
    /// <summary>Standard laut Treiber; null, wenn er keinen nennt.</summary>
    string? DefaultValue(uint id);
}

public interface IAmdSettings
{
    string? Unavailable { get; }
    /// <summary>Modus und Stufe; null, wenn die Karte das nicht unterstützt.</summary>
    (int Mode, int Level)? Tessellation { get; }
    void SetTessellation(int mode, int level);
    /// <summary>An oder aus und Stufe; null, wenn die Karte das nicht unterstützt.</summary>
    (bool Enabled, int Level)? AntiLag { get; }
    void SetAntiLag(bool enabled, int level);
}
