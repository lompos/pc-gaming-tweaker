using System.Management;
using Microsoft.Win32;

namespace GamingTweaker.Core.Platform.Real;

public sealed class RealNetwork(WriteGuard guard) : INetworkAdapters
{
    private const string Scope = @"root\StandardCimv2";
    private const string ClassPath = @"SYSTEM\CurrentControlSet\Control\Class\{4d36e972-e325-11ce-bfc1-08002be10318}";

    public IReadOnlyList<NetworkAdapter> Physical()
    {
        var keys = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        using (var parent = Registry.LocalMachine.OpenSubKey(ClassPath))
            foreach (var name in parent?.GetSubKeyNames().Where(n => n.Length == 4 && n.All(char.IsDigit)) ?? [])
            {
                using var key = parent!.OpenSubKey(name);
                if (key?.GetValue("NetCfgInstanceId") is string id) keys[id] = $@"{ClassPath}\{name}";
            }
        return Wmi.Query("SELECT DeviceID, InterfaceDescription FROM MSFT_NetAdapter WHERE ConnectorPresent = TRUE",
                r => (Id: (string)r["DeviceID"], Text: r["InterfaceDescription"] as string ?? ""), Scope)
            .Where(a => keys.ContainsKey(a.Id)).Select(a => new NetworkAdapter(a.Id, a.Text, keys[a.Id])).ToList();
    }

    public void Restart(string id)
    {
        guard.Demand();
        using var searcher = new ManagementObjectSearcher(Scope, $"SELECT * FROM MSFT_NetAdapter WHERE DeviceID = '{Guid.Parse(id):B}'");
        using var found = searcher.Get();
        foreach (var row in found)
            using (var adapter = (ManagementObject)row)
            {
                using var result = adapter.InvokeMethod("Restart", null, null);
                if (Convert.ToUInt32(result?["ReturnValue"] ?? 0u) is not 0u and var code) throw new InvalidOperationException(Tr($"The network adapter could not be restarted (code {code}).", $"Netzwerkkarte ließ sich nicht neu starten (Code {code})."));
                return;
            }
        throw new InvalidOperationException(Tr("Network adapter not found.", "Netzwerkkarte nicht gefunden."));
    }
}
