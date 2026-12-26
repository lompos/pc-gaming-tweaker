using System.Globalization;
using System.Text.RegularExpressions;
using GamingTweaker.Core.Model;
using GamingTweaker.Core.Platform;
using Microsoft.Win32;

namespace GamingTweaker.Core.Actions;

/// <summary>Ändert in einem Text der Form "A=1;B=2;" nur einen Teil. Einträge anderer Programme bleiben erhalten.</summary>
public sealed class RegistryListPartAction(RegistryRoot root, string path, string name, string part, string target, string? absent = null) : ITweakAction
{
    public string Key => $"regpart:{root}:{path}:{name}:{part}";

    private List<string> Parts(ISystem s) => ((s.Registry.Get(root, path, name)?.Value as string) ?? "")
        .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();

    private int IndexOf(List<string> parts) => parts.FindIndex(p => p.StartsWith(part + "=", StringComparison.OrdinalIgnoreCase));

    public Snapshot Read(ISystem s)
    {
        var parts = Parts(s);
        var i = IndexOf(parts);
        return i < 0 ? Snapshot.Missing : Snapshot.Of(parts[i][(part.Length + 1)..]);
    }

    public ActionState State(ISystem s) => (Read(s).Data ?? absent) is { } value
        ? value == target ? Read(s).Exists ? ActionState.Set : ActionState.SetByDefault : ActionState.NotSet
        : ActionState.Unknown;
    public void Apply(ISystem s) => Write(s, target);
    public void Restore(ISystem s, Snapshot original) => Write(s, original.Data);

    private void Write(ISystem s, string? value)
    {
        var parts = Parts(s);
        var i = IndexOf(parts);
        if (i >= 0 && value is null) parts.RemoveAt(i);
        else if (i >= 0) parts[i] = $"{part}={value}";
        else if (value is not null) parts.Add($"{part}={value}");

        if (parts.Count == 0)
        {
            s.Registry.DeleteValue(root, path, name);
            s.Registry.DeleteKeyIfEmpty(root, path);
        }
        else s.Registry.Set(root, path, name, new RegistryData(RegistryValueKind.String, string.Concat(parts.Select(p => p + ";"))));
    }
}

/// <summary>Sperrt ein Programm für den Benutzer im Explorer. Schon vorhandene Sperren bleiben bestehen.</summary>
public sealed class DisallowRunAction(string exe) : ITweakAction
{
    private const string Policy = @"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer";
    private const string ListPath = Policy + @"\DisallowRun";
    private const string Switch = "DisallowRun";

    public string Key => $"disallowrun:{exe}";

    private string? Slot(ISystem s) => s.Registry.ValueNames(RegistryRoot.User, ListPath)
        .FirstOrDefault(n => string.Equals(s.Registry.Get(RegistryRoot.User, ListPath, n)?.Value as string, exe, StringComparison.OrdinalIgnoreCase));

    private string SwitchState(ISystem s) => s.Registry.Get(RegistryRoot.User, Policy, Switch)?.Value is int v ? v.ToString(CultureInfo.InvariantCulture) : "";

    /// <summary>Data: Schalter, dann ob das Programm schon auf der Liste stand.</summary>
    public Snapshot Read(ISystem s) => Snapshot.Of($"{SwitchState(s)}|{(Slot(s) is null ? 0 : 1)}");

    public ActionState State(ISystem s) => (SwitchState(s) == "1" && Slot(s) is not null).AsState();

    public void Apply(ISystem s)
    {
        if (Slot(s) is null)
        {
            var used = s.Registry.ValueNames(RegistryRoot.User, ListPath).ToHashSet();
            var free = Enumerable.Range(1, 9999).Select(i => i.ToString(CultureInfo.InvariantCulture)).First(n => !used.Contains(n));
            s.Registry.Set(RegistryRoot.User, ListPath, free, new RegistryData(RegistryValueKind.String, exe));
        }
        s.Registry.Set(RegistryRoot.User, Policy, Switch, new RegistryData(RegistryValueKind.DWord, 1));
    }

    public void Restore(ISystem s, Snapshot original)
    {
        var p = original.Data!.Split('|');
        if (p[1] == "0" && Slot(s) is { } slot) s.Registry.DeleteValue(RegistryRoot.User, ListPath, slot);
        s.Registry.DeleteKeyIfEmpty(RegistryRoot.User, ListPath);
        if (p[0].Length == 0) s.Registry.DeleteValue(RegistryRoot.User, Policy, Switch);
        else s.Registry.Set(RegistryRoot.User, Policy, Switch, new RegistryData(RegistryValueKind.DWord, int.Parse(p[0], CultureInfo.InvariantCulture)));
        s.Registry.DeleteKeyIfEmpty(RegistryRoot.User, Policy);
    }
}

/// <summary>Standardprofil im Windows Terminal. Der Rest der Datei samt Kommentaren bleibt unverändert.</summary>
public sealed partial class TerminalDefaultProfileAction : ITweakAction
{
    /// <summary>Feste Kennung, unter der das Terminal PowerShell 7 selbst anlegt.</summary>
    public const string PowerShell7 = "{574e775e-4f2a-5b96-ac1e-a2962a402336}";

    public static string SettingsPath(ISystem s) =>
        Path.Combine(s.User.LocalAppData, @"Packages\Microsoft.WindowsTerminal_8wekyb3d8bbwe\LocalState\settings.json");

    [GeneratedRegex("(\"defaultProfile\"\\s*:\\s*\")([^\"]*)(\")")] private static partial Regex Setting();
    [GeneratedRegex("\\s*\"defaultProfile\"\\s*:\\s*\"[^\"]*\"\\s*,?")] private static partial Regex Line();

    public string Key => "terminal:defaultProfile";

    public Snapshot Read(ISystem s) => Setting().Match(s.Files.ReadText(SettingsPath(s))) is { Success: true } m ? Snapshot.Of(m.Groups[2].Value) : Snapshot.Missing;
    public ActionState State(ISystem s) => (Read(s).Data is { } p && (p.Equals(PowerShell7, StringComparison.OrdinalIgnoreCase) || p.Equals("PowerShell", StringComparison.OrdinalIgnoreCase))).AsState();
    public void Apply(ISystem s) => Write(s, PowerShell7);
    public void Restore(ISystem s, Snapshot original) => Write(s, original.Data);

    private static void Write(ISystem s, string? profile)
    {
        var path = SettingsPath(s);
        var text = s.Files.ReadText(path);
        if (profile is null) text = Line().Replace(text, "", 1);
        else if (Setting().IsMatch(text)) text = Setting().Replace(text, m => m.Groups[1].Value + profile + m.Groups[3].Value, 1);
        else
        {
            var brace = text.IndexOf('{');
            if (brace < 0) throw new InvalidOperationException(Tr("The terminal settings file is empty or damaged.", "Die Einstellungsdatei des Terminals ist leer oder beschädigt."));
            text = text.Insert(brace + 1, $"\n    \"defaultProfile\": \"{profile}\",");
        }
        s.Files.WriteText(path, text);
    }
}

/// <summary>Schaltet einen Autostart-Eintrag aus, genau wie der Task-Manager.</summary>
public sealed class StartupOffAction(RegistryRoot root, string list, string name) : ITweakAction
{
    private string Path => $@"Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\{list}";

    public string Key => $"startup:{root}:{list}:{name}";

    private byte[]? Stored(ISystem s) => s.Registry.Get(root, Path, name)?.Value as byte[];

    public Snapshot Read(ISystem s) => Stored(s) is { } b ? Snapshot.Of(Convert.ToHexString(b)) : Snapshot.Missing;

    /// <summary>Ungerades erstes Byte heißt ausgeschaltet.</summary>
    public ActionState State(ISystem s) => (Stored(s) is { Length: > 0 } b && (b[0] & 1) == 1).AsState();

    public void Apply(ISystem s)
    {
        var value = new byte[12];
        value[0] = 3;
        BitConverter.TryWriteBytes(value.AsSpan(4), DateTime.UtcNow.ToFileTimeUtc());
        s.Registry.Set(root, Path, name, new RegistryData(RegistryValueKind.Binary, value));
    }

    public void Restore(ISystem s, Snapshot original)
    {
        if (original.Exists) s.Registry.Set(root, Path, name, new RegistryData(RegistryValueKind.Binary, Convert.FromHexString(original.Data!)));
        else s.Registry.DeleteValue(root, Path, name);
    }
}
