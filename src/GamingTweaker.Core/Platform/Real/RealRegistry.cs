using Microsoft.Win32;

namespace GamingTweaker.Core.Platform.Real;

public sealed class RealRegistry(WriteGuard guard, string userSid) : IRegistry
{
    private RegistryKey Base(RegistryRoot root) =>
        RegistryKey.OpenBaseKey(root == RegistryRoot.Machine ? RegistryHive.LocalMachine : RegistryHive.Users, RegistryView.Registry64);

    private string Full(RegistryRoot root, string path) => root switch
    {
        RegistryRoot.Machine => path,
        RegistryRoot.NetworkService => $@"S-1-5-20\{path}",
        _ => $@"{userSid}\{path}",
    };

    private RegistryKey? OpenRead(RegistryRoot root, string path)
    {
        using var hive = Base(root);
        return hive.OpenSubKey(Full(root, path), writable: false);
    }

    public bool KeyExists(RegistryRoot root, string path)
    {
        using var key = OpenRead(root, path);
        return key is not null;
    }

    public RegistryData? Get(RegistryRoot root, string path, string name)
    {
        using var key = OpenRead(root, path);
        var value = key?.GetValue(name, null, RegistryValueOptions.DoNotExpandEnvironmentNames);
        return value is null ? null : new RegistryData(key!.GetValueKind(name), value);
    }

    public void Set(RegistryRoot root, string path, string name, RegistryData data)
    {
        guard.Demand();
        using var hive = Base(root);
        if (root == RegistryRoot.User)
        {
            // Ohne geladenes Benutzerprofil würde CreateSubKey unter HKEY_USERS einen falschen Zweig anlegen.
            using var profile = hive.OpenSubKey(userSid) ?? throw new InvalidOperationException(Tr("The profile of the signed-in user is not loaded.", "Das Profil des angemeldeten Benutzers ist nicht geladen."));
        }
        using var key = hive.CreateSubKey(Full(root, path), writable: true);
        key.SetValue(name, data.Value, data.Kind);
    }

    public void DeleteValue(RegistryRoot root, string path, string name)
    {
        guard.Demand();
        using var hive = Base(root);
        using var key = hive.OpenSubKey(Full(root, path), writable: true);
        key?.DeleteValue(name, throwOnMissingValue: false);
    }

    public void DeleteKeyIfEmpty(RegistryRoot root, string path)
    {
        guard.Demand();
        using var hive = Base(root);
        using (var key = hive.OpenSubKey(Full(root, path)))
            if (key is null || key.ValueCount > 0 || key.SubKeyCount > 0) return;
        hive.DeleteSubKey(Full(root, path), throwOnMissingSubKey: false);
    }

    public IReadOnlyList<string> SubKeyNames(RegistryRoot root, string path)
    {
        using var key = OpenRead(root, path);
        return key?.GetSubKeyNames() ?? [];
    }

    public IReadOnlyList<string> ValueNames(RegistryRoot root, string path)
    {
        using var key = OpenRead(root, path);
        return key?.GetValueNames() ?? [];
    }
}
