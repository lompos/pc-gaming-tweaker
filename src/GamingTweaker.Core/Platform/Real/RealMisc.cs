using System.Management;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace GamingTweaker.Core.Platform.Real;

public sealed class RealBootConfig(WriteGuard guard) : IBootConfig
{
    private Dictionary<string, string>? _cache;

    private Dictionary<string, string> Load()
    {
        if (_cache is not null) return _cache;
        var (code, output) = Tool.Run("bcdedit.exe", "/enum", "{current}");
        if (code != 0) throw new InvalidOperationException(Tr("The boot configuration can only be read with administrator rights.", "Die Startkonfiguration ist nur mit Adminrechten lesbar."));
        return _cache = Parse(output);
    }

    /// <summary>Die Namen der Einträge übersetzt Windows nicht, Ja und Nein je nach Sprache schon.</summary>
    internal static Dictionary<string, string> Parse(string output)
    {
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (Match m in Regex.Matches(output, @"^([a-z]+)[ \t]+(\S[^\r\n]*?)\s*$", RegexOptions.Multiline))
            result[m.Groups[1].Value] = m.Groups[2].Value.ToLowerInvariant() switch { "ja" => "yes", "nein" => "no", var v => v };
        return result;
    }

    public string? Get(string element) => Load().GetValueOrDefault(element);

    public void Set(string element, string value)
    {
        guard.Demand();
        _cache = null;
        Tool.Require("bcdedit.exe", "/set", "{current}", element, value);
    }

    public void Delete(string element)
    {
        guard.Demand();
        _cache = null;
        Tool.Require("bcdedit.exe", "/deletevalue", "{current}", element);
    }
}

public sealed class RealFiles(WriteGuard guard) : IFiles
{
    public bool Exists(string path) => File.Exists(path);
    public IReadOnlyList<string> List(string directory) => Directory.Exists(directory) ? Directory.GetFiles(directory) : [];
    public string ReadText(string path) => File.ReadAllText(path);

    public void WriteText(string path, string content)
    {
        guard.Demand();
        File.WriteAllText(path, content, new UTF8Encoding(false));
    }
}

public sealed class RealWindowsUpdate(WriteGuard guard) : IWindowsUpdateSource
{
    private const string MicrosoftUpdate = "7971f918-a847-4430-9279-4a52d1efe18d";

    private static dynamic Manager() =>
        Activator.CreateInstance(Type.GetTypeFromProgID("Microsoft.Update.ServiceManager", throwOnError: true)!)!;

    public bool MicrosoftUpdateRegistered
    {
        get
        {
            foreach (var service in Manager().Services)
                if (string.Equals((string)service.ServiceID, MicrosoftUpdate, StringComparison.OrdinalIgnoreCase))
                    return (bool)service.IsRegisteredWithAU;
            return false;
        }
    }

    public void SetMicrosoftUpdate(bool registered)
    {
        guard.Demand();
        if (registered) Manager().AddService2(MicrosoftUpdate, 7, "");
        else Manager().RemoveService(MicrosoftUpdate);
    }
}

public sealed class RealRestorePoints(WriteGuard guard) : IRestorePoints
{
    private const string Path = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\SystemRestore";
    private const string Frequency = "SystemRestorePointCreationFrequency";

    public void Create(string description)
    {
        guard.Demand();
        ManagementClass restore;
        try
        {
            restore = new ManagementClass(@"root\default", "SystemRestore", null);
            restore.Get();
        }
        catch (ManagementException ex)
        {
            throw new InvalidOperationException(Tr("This version of Windows does not support restore points.", "Dieses Windows bietet keine Wiederherstellungspunkte an."), ex);
        }

        using (restore)
        using (var key = Registry.LocalMachine.CreateSubKey(Path, writable: true))
        {
            var drive = System.IO.Path.GetPathRoot(Environment.SystemDirectory)!;
            Invoke(restore, "Enable", ("Drive", drive), ("WaitTillEnabled", true));

            // Windows legt sonst höchstens einen Punkt in 24 Stunden an und meldet trotzdem Erfolg.
            var before = key.GetValue(Frequency);
            var newest = Newest();
            try
            {
                key.SetValue(Frequency, 0, RegistryValueKind.DWord);
                Invoke(restore, "CreateRestorePoint", ("Description", description), ("RestorePointType", 12), ("EventType", 100));
            }
            finally
            {
                if (before is null) key.DeleteValue(Frequency, false);
                else key.SetValue(Frequency, before, RegistryValueKind.DWord);
            }
            // Der neue Punkt erscheint erst kurz nach der Erfolgsmeldung in der Liste.
            if (!SpinWait.SpinUntil(() => { if (Newest() > newest) return true; Thread.Sleep(500); return false; }, TimeSpan.FromSeconds(20))) throw new InvalidOperationException(Tr("Windows did not create a new restore point.", "Windows hat keinen neuen Wiederherstellungspunkt angelegt."));
        }
    }

    private static uint Newest() =>
        Wmi.Query("SELECT SequenceNumber FROM SystemRestore", r => Convert.ToUInt32(r["SequenceNumber"]), @"root\default").DefaultIfEmpty(0u).Max();

    private static void Invoke(ManagementClass target, string method, params (string Name, object Value)[] args)
    {
        using var input = target.GetMethodParameters(method);
        foreach (var (name, value) in args)
            if (input.Properties.Cast<PropertyData>().Any(p => p.Name == name)) input[name] = value;
        using var output = target.InvokeMethod(method, input, null);
        var code = Convert.ToUInt32(output["ReturnValue"]);
        if (code != 0) throw new InvalidOperationException(Tr($"Windows reported error {code} in System Protection.", $"Windows meldet Fehler {code} beim Computerschutz."));
    }
}
