using GamingTweaker.Core.Platform;
using Microsoft.Win32;

namespace GamingTweaker.Tests.Fakes;

/// <summary>Windows im Arbeitsspeicher. Kein Test, der das nutzt, kann den PC verändern.</summary>
public sealed class FakeSystem : ISystem
{
    public FakeUser User { get; } = new();
    public FakeRegistry Registry { get; } = new();
    public FakeServices Services { get; } = new();
    public FakePower Power { get; } = new();
    public FakeUi Ui { get; } = new();
    public FakeDisplays Displays { get; } = new();
    public FakeBluetooth Bluetooth { get; } = new();
    public FakeNetwork Network { get; } = new();
    public FakeBoot Boot { get; } = new();
    public FakeFiles Files { get; } = new();
    public FakeWindowsUpdate WindowsUpdate { get; } = new();
    public FakeRestorePoints RestorePoints { get; } = new();
    public FakeNvidia Nvidia { get; } = new();
    public FakeAmd Amd { get; } = new();

    /// <summary>Netzwerkkarte, deren Treiber die genannten Funktionen mit An und Aus anbietet, so wie Windows sie ablegt.</summary>
    public void AddCard(string id, string name, string key, params (string Keyword, string? Value, string? Default)[] features)
    {
        var path = $@"SYSTEM\Class\{key}";
        Network.Adapters.Add(new(id, name, path));
        foreach (var (keyword, value, standard) in features)
        {
            foreach (var choice in new[] { "0", "1" }) Registry.Seed(RegistryRoot.Machine, $@"{path}\Ndi\Params\{keyword}\enum", choice, choice, RegistryValueKind.String);
            if (standard is not null) Registry.Seed(RegistryRoot.Machine, $@"{path}\Ndi\Params\{keyword}", "default", standard, RegistryValueKind.String);
            if (value is not null) Registry.Seed(RegistryRoot.Machine, path, keyword, value, RegistryValueKind.String);
        }
    }

    IUserContext ISystem.User => User;
    IRegistry ISystem.Registry => Registry;
    IServiceManager ISystem.Services => Services;
    IPowerSettings ISystem.Power => Power;
    IUiEffects ISystem.Ui => Ui;
    IDisplays ISystem.Displays => Displays;
    IBluetooth ISystem.Bluetooth => Bluetooth;
    INetworkAdapters ISystem.Network => Network;
    IBootConfig ISystem.Boot => Boot;
    IFiles ISystem.Files => Files;
    IWindowsUpdateSource ISystem.WindowsUpdate => WindowsUpdate;
    IRestorePoints ISystem.RestorePoints => RestorePoints;
    INvidiaSettings ISystem.Nvidia => Nvidia;
    IAmdSettings ISystem.Amd => Amd;
}

public sealed class FakeUser : IUserContext
{
    public string Sid { get; set; } = "S-1-5-21-1";
    public bool IsProcessUser { get; set; } = true;
    public string LocalAppData => @"C:\Users\Test\AppData\Local";
    public string RoamingAppData => @"C:\Users\Test\AppData\Roaming";
}

public sealed class FakeRegistry : IRegistry
{
    private readonly Dictionary<string, Dictionary<string, RegistryData>> _keys = new(StringComparer.OrdinalIgnoreCase);

    public int Writes { get; private set; }
    public bool IgnoreWrites { get; set; }
    public Action<string>? OnWrite { get; set; }

    /// <summary>Dieser Zweig lässt sich nicht lesen, wie ohne Adminrechte.</summary>
    public RegistryRoot? Denied { get; set; }

    private static string Id(RegistryRoot root, string path) => $"{root}\\{path}";

    public bool KeyExists(RegistryRoot root, string path) =>
        _keys.Keys.Any(k => k.Equals(Id(root, path), StringComparison.OrdinalIgnoreCase)
                            || k.StartsWith(Id(root, path) + "\\", StringComparison.OrdinalIgnoreCase));

    public RegistryData? Get(RegistryRoot root, string path, string name) =>
        root == Denied ? throw new System.Security.SecurityException() : _keys.TryGetValue(Id(root, path), out var values) && values.TryGetValue(name, out var data) ? data : null;

    public void Seed(RegistryRoot root, string path, string name, object value, RegistryValueKind kind = RegistryValueKind.DWord)
    {
        if (!_keys.TryGetValue(Id(root, path), out var values))
            _keys[Id(root, path)] = values = new(StringComparer.OrdinalIgnoreCase);
        values[name] = new RegistryData(kind, value);
    }

    public void Set(RegistryRoot root, string path, string name, RegistryData data)
    {
        OnWrite?.Invoke(name);
        Writes++;
        if (!IgnoreWrites) Seed(root, path, name, data.Value, data.Kind);
    }

    public void DeleteValue(RegistryRoot root, string path, string name)
    {
        OnWrite?.Invoke(name);
        Writes++;
        if (_keys.TryGetValue(Id(root, path), out var values)) values.Remove(name);
    }

    public void DeleteKeyIfEmpty(RegistryRoot root, string path)
    {
        if (_keys.TryGetValue(Id(root, path), out var values) && values.Count == 0 && SubKeyNames(root, path).Count == 0)
            _keys.Remove(Id(root, path));
    }

    public IReadOnlyList<string> SubKeyNames(RegistryRoot root, string path)
    {
        var prefix = Id(root, path) + "\\";
        return _keys.Keys.Where(k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            .Select(k => k[prefix.Length..].Split('\\')[0]).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
    }

    public IReadOnlyList<string> ValueNames(RegistryRoot root, string path) =>
        _keys.TryGetValue(Id(root, path), out var values) ? values.Keys.ToList() : [];

    /// <summary>Abbild aller Werte, um "vorher gleich nachher" zu prüfen.</summary>
    public string Dump() => string.Join('\n', _keys.OrderBy(k => k.Key, StringComparer.OrdinalIgnoreCase).SelectMany(k =>
        k.Value.OrderBy(v => v.Key, StringComparer.OrdinalIgnoreCase)
            .Select(v => $"{k.Key}|{v.Key}|{v.Value.Kind}|{GamingTweaker.Core.Actions.RegistryAction.Encode(v.Value)}")));
}

public sealed class FakeServices : IServiceManager
{
    public Dictionary<string, ServiceInfo> All { get; } = new(StringComparer.OrdinalIgnoreCase);
    public ServiceInfo? Get(string name) => All.GetValueOrDefault(name);
    public void SetStart(string name, ServiceStart start) => All[name] = All[name] with { Start = start };
    public void Stop(string name) => All[name] = All[name] with { Running = false };
    public void Start(string name) => All[name] = All[name] with { Running = true };
}

public sealed class FakePower : IPowerSettings
{
    public static readonly Guid Balanced = new("381b4222-f694-41f0-9685-ff5bb260df2e");
    public Dictionary<Guid, string> Schemes { get; } = new() { [Balanced] = "Ausbalanciert" };
    public Dictionary<(Guid, bool, Guid, Guid), uint> Values { get; } = [];
    public Guid ActiveScheme { get; private set; } = Balanced;
    IReadOnlyList<Guid> IPowerSettings.Schemes => Schemes.Keys.ToList();
    public bool SchemeExists(Guid scheme) => Schemes.ContainsKey(scheme);
    public string? SchemeName(Guid scheme) => Schemes.GetValueOrDefault(scheme);
    public void Activate(Guid scheme) => ActiveScheme = SchemeExists(scheme) ? scheme : throw new InvalidOperationException("Plan fehlt");
    public void Duplicate(Guid source, Guid destination) => Schemes[destination] = "Ultimative Leistung";
    public void Delete(Guid scheme) => Schemes.Remove(scheme);
    public uint? ReadIndex(Guid scheme, bool onBattery, Guid subGroup, Guid setting) =>
        SchemeExists(scheme) ? Values.GetValueOrDefault((scheme, onBattery, subGroup, setting), 900u) : null;
    public void WriteIndex(Guid scheme, bool onBattery, Guid subGroup, Guid setting, uint value) =>
        Values[(scheme, onBattery, subGroup, setting)] = value;
    public bool HibernateEnabled { get; set; }
    public void SetHibernate(bool enabled) => HibernateEnabled = enabled;
}

public sealed class FakeUi : IUiEffects
{
    public Dictionary<UiEffect, bool> Values { get; } = Enum.GetValues<UiEffect>().ToDictionary(e => e, _ => true);
    public bool Get(UiEffect effect) => Values[effect];
    public void Set(UiEffect effect, bool on) => Values[effect] = on;
    public MouseAcceleration Mouse { get; set; } = new(6, 10, 1);
}

public sealed class FakeDisplays : IDisplays
{
    public List<DisplayMode> Modes { get; } = [new(@"\\.\DISPLAY1", "Testmonitor", 1920, 1080, 32, 60, 144)];
    public HardwareScheduling? Scheduling { get; set; } = new(true, false);
    public IReadOnlyList<DisplayMode> Current() => Modes.ToList();
    public void SetHertz(string device, int hertz)
    {
        var i = Modes.FindIndex(m => m.Device == device);
        Modes[i] = Modes[i] with { Hertz = hertz };
    }
}

public sealed class FakeBluetooth : IBluetooth
{
    public bool? IsOn { get; set; } = true;
    public void Set(bool on) => IsOn = on;
    public bool HasInputDevices { get; set; }
}

public sealed class FakeNetwork : INetworkAdapters
{
    public List<NetworkAdapter> Adapters { get; } = [];
    public List<string> Restarted { get; } = [];
    public IReadOnlyList<NetworkAdapter> Physical() => Adapters;
    public void Restart(string id) => Restarted.Add(id);
}

public sealed class FakeBoot : IBootConfig
{
    public Dictionary<string, string> Values { get; } = [];
    public string? Get(string element) => Values.GetValueOrDefault(element);
    public void Set(string element, string value) => Values[element] = value;
    public void Delete(string element) => Values.Remove(element);
}

public sealed class FakeFiles : IFiles
{
    public Dictionary<string, string> All { get; } = new(StringComparer.OrdinalIgnoreCase);
    public bool Exists(string path) => All.ContainsKey(path);
    public IReadOnlyList<string> List(string directory) =>
        All.Keys.Where(k => string.Equals(Path.GetDirectoryName(k), directory, StringComparison.OrdinalIgnoreCase)).ToList();
    public string ReadText(string path) => All[path];
    public void WriteText(string path, string content) => All[path] = content;
}

public sealed class FakeWindowsUpdate : IWindowsUpdateSource
{
    public bool MicrosoftUpdateRegistered { get; private set; } = true;
    public void SetMicrosoftUpdate(bool registered) => MicrosoftUpdateRegistered = registered;
}

public sealed class FakeRestorePoints : IRestorePoints
{
    public string? Failure { get; set; }
    public int Created { get; private set; }
    public void Create(string description)
    {
        if (Failure is not null) throw new InvalidOperationException(Failure);
        Created++;
    }
}

public sealed class FakeNvidia : INvidiaSettings
{
    public string? Unavailable { get; set; }
    public Dictionary<uint, string> UserValues { get; } = [];
    public Dictionary<uint, string> Defaults { get; } = [];
    public Dictionary<uint, List<string>> Available { get; } = [];
    public DriverSetting? Get(uint id) =>
        UserValues.TryGetValue(id, out var v) ? new(v, true) : Defaults.TryGetValue(id, out var d) ? new(d, false) : null;
    public void SetDword(uint id, uint value) => UserValues[id] = value.ToString();
    public void SetText(uint id, string value) => UserValues[id] = value;
    public void RestoreDefault(uint id) => UserValues.Remove(id);
    public IReadOnlyList<string> AvailableValues(uint id) => Available.GetValueOrDefault(id) ?? [];
    public string? DefaultValue(uint id) => Defaults.GetValueOrDefault(id);
}

public sealed class FakeAmd : IAmdSettings
{
    public string? Unavailable { get; set; }
    public (int Mode, int Level)? Tessellation { get; set; } = (0, 64);
    public void SetTessellation(int mode, int level) => Tessellation = (mode, level);
    public (bool Enabled, int Level)? AntiLag { get; set; } = (false, 0);
    public void SetAntiLag(bool enabled, int level) => AntiLag = (enabled, level);
}
