using System.Management;

namespace GamingTweaker.Core.Platform.Real;

internal static class Wmi
{
    /// <summary>Fragt ab und wandelt jede Zeile sofort um, damit keine COM-Objekte offen bleiben.</summary>
    public static List<T> Query<T>(string query, Func<ManagementBaseObject, T> map, string scope = @"root\cimv2")
    {
        using var searcher = new ManagementObjectSearcher(new ManagementScope(scope), new ObjectQuery(query),
            new System.Management.EnumerationOptions { Timeout = TimeSpan.FromSeconds(20), ReturnImmediately = false });
        using var rows = searcher.Get();
        var result = new List<T>();
        foreach (var row in rows)
            using (row) result.Add(map(row));
        return result;
    }
}
