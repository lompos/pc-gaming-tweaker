using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32;

namespace GamingTweaker.Core.Platform.Real;

public sealed class RealPower(WriteGuard guard) : IPowerSettings
{
    private static void Check(uint error)
    {
        if (error != 0) throw new Win32Exception((int)error);
    }

    public Guid ActiveScheme
    {
        get
        {
            Check(PowerGetActiveScheme(0, out var pointer));
            try { return Marshal.PtrToStructure<Guid>(pointer); }
            finally { LocalFree(pointer); }
        }
    }

    public IReadOnlyList<Guid> Schemes
    {
        get
        {
            var result = new List<Guid>();
            for (uint i = 0; ; i++)
            {
                var size = 16u;
                var buffer = new byte[16];
                var error = PowerEnumerate(0, 0, 0, 16 /* ACCESS_SCHEME */, i, buffer, ref size);
                if (error == 259 /* keine weiteren */) return result;
                Check(error);
                result.Add(new Guid(buffer));
            }
        }
    }

    public string? SchemeName(Guid scheme)
    {
        var size = 0u;
        PowerReadFriendlyName(0, ref scheme, 0, 0, null, ref size);
        if (size == 0) return null;
        var buffer = new byte[size];
        return PowerReadFriendlyName(0, ref scheme, 0, 0, buffer, ref size) == 0 ? Encoding.Unicode.GetString(buffer, 0, (int)size).TrimEnd('\0') : null;
    }

    public void Activate(Guid scheme)
    {
        guard.Demand();
        Check(PowerSetActiveScheme(0, ref scheme));
    }

    public void Duplicate(Guid source, Guid destination)
    {
        guard.Demand();
        var pointer = Marshal.AllocHGlobal(16);
        try
        {
            Marshal.StructureToPtr(destination, pointer, false);
            var target = pointer;
            Check(PowerDuplicateScheme(0, ref source, ref target));
        }
        finally { Marshal.FreeHGlobal(pointer); }
    }

    public void Delete(Guid scheme)
    {
        guard.Demand();
        Check(PowerDeleteScheme(0, ref scheme));
    }

    public uint? ReadIndex(Guid scheme, bool onBattery, Guid subGroup, Guid setting)
    {
        var error = onBattery
            ? PowerReadDCValueIndex(0, ref scheme, ref subGroup, ref setting, out var value)
            : PowerReadACValueIndex(0, ref scheme, ref subGroup, ref setting, out value);
        return error == 0 ? value : null;
    }

    public void WriteIndex(Guid scheme, bool onBattery, Guid subGroup, Guid setting, uint value)
    {
        guard.Demand();
        Check(onBattery
            ? PowerWriteDCValueIndex(0, ref scheme, ref subGroup, ref setting, value)
            : PowerWriteACValueIndex(0, ref scheme, ref subGroup, ref setting, value));
        // Der aktive Plan übernimmt neue Werte erst, wenn er erneut gesetzt wird.
        if (ActiveScheme == scheme) Activate(scheme);
    }

    public bool HibernateEnabled
    {
        get
        {
            using var key = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control\Power");
            return (key?.GetValue("HibernateEnabled") ?? key?.GetValue("HibernateEnabledDefault")) is 1;
        }
    }

    public void SetHibernate(bool enabled)
    {
        guard.Demand();
        var (code, _) = Tool.Run("powercfg.exe", "/hibernate", enabled ? "on" : "off");
        if (code != 0) throw new InvalidOperationException(Tr("This PC does not support hibernation, or it is disabled.", "Dieser PC unterstützt den Ruhezustand nicht, oder er ist gesperrt."));
    }

    [DllImport("kernel32.dll")] private static extern nint LocalFree(nint memory);
    [DllImport("powrprof.dll")] private static extern uint PowerGetActiveScheme(nint root, out nint scheme);
    [DllImport("powrprof.dll")] private static extern uint PowerSetActiveScheme(nint root, ref Guid scheme);
    [DllImport("powrprof.dll")] private static extern uint PowerEnumerate(nint root, nint scheme, nint sub, uint access, uint index, byte[] buffer, ref uint size);
    [DllImport("powrprof.dll")] private static extern uint PowerReadFriendlyName(nint root, ref Guid scheme, nint sub, nint setting, byte[]? buffer, ref uint size);
    [DllImport("powrprof.dll")] private static extern uint PowerDuplicateScheme(nint root, ref Guid source, ref nint destination);
    [DllImport("powrprof.dll")] private static extern uint PowerDeleteScheme(nint root, ref Guid scheme);
    [DllImport("powrprof.dll")] private static extern uint PowerReadACValueIndex(nint root, ref Guid scheme, ref Guid sub, ref Guid setting, out uint value);
    [DllImport("powrprof.dll")] private static extern uint PowerReadDCValueIndex(nint root, ref Guid scheme, ref Guid sub, ref Guid setting, out uint value);
    [DllImport("powrprof.dll")] private static extern uint PowerWriteACValueIndex(nint root, ref Guid scheme, ref Guid sub, ref Guid setting, uint value);
    [DllImport("powrprof.dll")] private static extern uint PowerWriteDCValueIndex(nint root, ref Guid scheme, ref Guid sub, ref Guid setting, uint value);
}
