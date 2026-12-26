using System.Runtime.InteropServices;
using GamingTweaker.Core.Platform.Real;
using Microsoft.Win32;

namespace GamingTweaker.Core.Hardware;

public sealed record MemoryModule(int RatedMtps, int ConfiguredMtps);

public sealed record SystemInfo(bool IsLaptop, string CpuName, int Cores, int Threads, int Build, int Revision, string WindowsName,
    IReadOnlyList<MemoryModule> Memory, bool? MemoryIntegrityRunning)
{
    /// <summary>Ryzen X3D mit zwei Chiplets, von denen nur eines den großen Cache hat.</summary>
    public bool IsDualCcdX3D => new[] { "7900X3D", "7950X3D", "7945HX3D", "9900X3D", "9950X3D", "9955HX3D" }
        .Any(n => CpuName.Contains(n, StringComparison.OrdinalIgnoreCase));

    public string BuildText => $"{WindowsName}, Build {Build}.{Revision}";
}

/// <summary>Liest aus, was im PC steckt. Ändert nichts.</summary>
public static class HardwareProbe
{
    public static IReadOnlyList<GpuInfo> Gpus()
    {
        // CompatibleID CC_03xx heißt Grafikgerät und gilt auch ohne jeden Treiber.
        var devices = Wmi.Query("SELECT DeviceID, Name, Service, ConfigManagerErrorCode, CompatibleID FROM Win32_PnPEntity WHERE Present = TRUE AND DeviceID LIKE 'PCI\\\\%'",
            r => (Id: (string)r["DeviceID"], Name: r["Name"] as string ?? Tr("Unknown graphics device", "Unbekannte Grafik"), Service: r["Service"] as string,
                Code: Convert.ToInt32(r["ConfigManagerErrorCode"] ?? 0), Compatible: r["CompatibleID"] as string[] ?? []));
        return devices.Where(d => d.Compatible.Any(c => c.Contains("CC_03", StringComparison.OrdinalIgnoreCase))).Select(d =>
        {
            using var node = Registry.LocalMachine.OpenSubKey($@"SYSTEM\CurrentControlSet\Enum\{d.Id}");
            var path = node?.GetValue("Driver") is string driver ? $@"SYSTEM\CurrentControlSet\Control\Class\{driver}" : null;
            using var key = path is null ? null : Registry.LocalMachine.OpenSubKey(path);
            return GpuInfo.From(new GpuDevice(d.Id, d.Name, key?.GetValue("ProviderName") as string, d.Service, d.Code,
                key?.GetValue("DriverVersion") as string, key?.GetValue("RadeonSoftwareVersion") as string, path));
        }).ToList();
    }

    public static SystemInfo ReadSystem()
    {
        var chassis = Try(() => Wmi.Query("SELECT ChassisTypes FROM Win32_SystemEnclosure", r => r["ChassisTypes"] as ushort[] ?? []).SelectMany(x => x).ToList(), []);
        var laptop = chassis.Any(c => c is 8 or 9 or 10 or 14 or 30 or 31 or 32) || PowerDeterminePlatformRoleEx(2) is 2 or 8;
        var cpu = Try(() => Wmi.Query("SELECT Name, NumberOfCores, NumberOfLogicalProcessors FROM Win32_Processor",
            r => ((r["Name"] as string ?? "").Trim(), Convert.ToInt32(r["NumberOfCores"]), Convert.ToInt32(r["NumberOfLogicalProcessors"]))), [])
            .DefaultIfEmpty((Tr("Unknown processor", "Unbekannter Prozessor"), 0, 0)).First();
        var memory = Try(() => Wmi.Query("SELECT Speed, ConfiguredClockSpeed FROM Win32_PhysicalMemory",
            r => new MemoryModule(Convert.ToInt32(r["Speed"] ?? 0), Convert.ToInt32(r["ConfiguredClockSpeed"] ?? 0))), []);
        var integrity = Try<bool?>(() => Wmi.Query("SELECT SecurityServicesRunning FROM Win32_DeviceGuard",
            r => (r["SecurityServicesRunning"] as uint[] ?? []).Contains(2u), @"root\Microsoft\Windows\DeviceGuard").Any(x => x), null);

        using var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion");
        var build = int.TryParse(key?.GetValue("CurrentBuild") as string, out var b) ? b : 0;
        // ProductName sagt auch unter Windows 11 noch "Windows 10".
        var name = (key?.GetValue("ProductName") as string ?? "Windows").Replace("Windows 10", "Windows 11");
        var display = key?.GetValue("DisplayVersion") as string;
        return new SystemInfo(laptop, cpu.Item1, cpu.Item2, cpu.Item3, build, key?.GetValue("UBR") as int? ?? 0,
            display is null ? name : $"{name} {display}", memory, integrity);
    }

    /// <summary>
    /// Ob Resizable BAR läuft: Dann reicht ein Speicherfenster der Karte über die alten 256 MB hinaus. null, wenn nicht auslesbar.
    /// </summary>
    public static bool? ResizableBar(GpuInfo gpu) =>
        DeviceMemory.LargestWindow(gpu.PnpId) is { } size and >= 256UL << 20 ? size > 256UL << 20 : null;

    private static T Try<T>(Func<T> read, T fallback)
    {
        try { return read(); }
        catch (Exception ex) when (ex is global::System.Management.ManagementException or COMException or UnauthorizedAccessException or InvalidCastException or FormatException) { return fallback; }
    }

    [DllImport("powrprof.dll")] private static extern int PowerDeterminePlatformRoleEx(uint version);
}
