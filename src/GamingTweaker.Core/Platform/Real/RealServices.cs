using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.ServiceProcess;
using Microsoft.Win32;

namespace GamingTweaker.Core.Platform.Real;

public sealed class RealServices(WriteGuard guard) : IServiceManager
{
    private static readonly TimeSpan Patience = TimeSpan.FromSeconds(20);

    public ServiceInfo? Get(string name)
    {
        using var key = Registry.LocalMachine.OpenSubKey($@"SYSTEM\CurrentControlSet\Services\{name}");
        if (key?.GetValue("Start") is not int start) return null;
        using var controller = new ServiceController(name);
        bool running;
        try { running = controller.Status is ServiceControllerStatus.Running or ServiceControllerStatus.StartPending; }
        catch (InvalidOperationException) { return null; }
        return new ServiceInfo(name, (ServiceStart)start, running, Company(key.GetValue("ImagePath") as string));
    }

    private static string? Company(string? imagePath)
    {
        if (string.IsNullOrWhiteSpace(imagePath)) return null;
        var path = Environment.ExpandEnvironmentVariables(imagePath.Trim());
        if (path.StartsWith('"')) path = path[1..].Split('"')[0];
        else if (path.IndexOf(".exe", StringComparison.OrdinalIgnoreCase) is >= 0 and var end) path = path[..(end + 4)];
        return File.Exists(path) ? FileVersionInfo.GetVersionInfo(path).CompanyName : null;
    }

    public void SetStart(string name, ServiceStart start)
    {
        guard.Demand();
        var manager = OpenSCManager(null, null, 0x0001);
        if (manager == 0) throw new Win32Exception();
        try
        {
            var service = OpenService(manager, name, 0x0002);
            if (service == 0) throw new Win32Exception();
            try
            {
                const uint keep = 0xFFFFFFFF;
                if (!ChangeServiceConfig(service, keep, (uint)start, keep, null, null, 0, null, null, null, null)) throw new Win32Exception();
            }
            finally { CloseServiceHandle(service); }
        }
        finally { CloseServiceHandle(manager); }
    }

    public void Stop(string name)
    {
        guard.Demand();
        using var controller = new ServiceController(name);
        if (controller.Status == ServiceControllerStatus.Stopped) return;
        controller.Stop();
        controller.WaitForStatus(ServiceControllerStatus.Stopped, Patience);
    }

    public void Start(string name)
    {
        guard.Demand();
        using var controller = new ServiceController(name);
        if (controller.Status == ServiceControllerStatus.Running) return;
        controller.Start();
        controller.WaitForStatus(ServiceControllerStatus.Running, Patience);
    }

    [DllImport("advapi32.dll", EntryPoint = "OpenSCManagerW", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern nint OpenSCManager(string? machine, string? database, uint access);
    [DllImport("advapi32.dll", EntryPoint = "OpenServiceW", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern nint OpenService(nint manager, string name, uint access);
    [DllImport("advapi32.dll", EntryPoint = "ChangeServiceConfigW", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool ChangeServiceConfig(nint service, uint type, uint start, uint error, string? path, string? group, nint tag, string? deps, string? account, string? password, string? display);
    [DllImport("advapi32.dll")] private static extern bool CloseServiceHandle(nint handle);
}
