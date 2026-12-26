using System.Runtime.InteropServices;

namespace GamingTweaker.Core.Platform.Real;

/// <summary>Fragt den Grafikkern von Windows, ob die Grafikkarte ihre Aufgaben gerade selbst plant. Aufbau nach d3dkmthk.h.</summary>
internal static class GpuScheduling
{
    private const int Wddm27Caps = 70;

    public static HardwareScheduling? Read()
    {
        var list = new EnumAdapters();
        if (D3DKMTEnumAdapters2(ref list) != 0 || list.Count == 0) return null;
        var adapters = new AdapterInfo[list.Count];
        var pin = GCHandle.Alloc(adapters, GCHandleType.Pinned);
        try
        {
            list.Adapters = pin.AddrOfPinnedObject();
            if (D3DKMTEnumAdapters2(ref list) != 0) return null;
        }
        finally { pin.Free(); }

        var answers = new List<uint>();
        foreach (var adapter in adapters.Take((int)list.Count))
        {
            if (Caps(adapter.Handle) is { } caps) answers.Add(caps);
            var close = adapter.Handle;
            _ = D3DKMTCloseAdapter(ref close);
        }
        if (answers.Count == 0) return null;
        // Neben der Grafikkarte meldet Windows auch Geräte ohne diese Funktion, etwa die Softwaregrafik.
        var able = answers.Where(a => (a & 1) != 0).ToList();
        return new HardwareScheduling(able.Count > 0, able.Count > 0 && able.All(a => (a & 2) != 0));
    }

    private static uint? Caps(uint adapter)
    {
        var data = Marshal.AllocHGlobal(4);
        try
        {
            Marshal.WriteInt32(data, 0);
            var query = new QueryInfo { Adapter = adapter, Type = Wddm27Caps, Data = data, Size = 4 };
            return D3DKMTQueryAdapterInfo(ref query) == 0 ? (uint)Marshal.ReadInt32(data) : null;
        }
        finally { Marshal.FreeHGlobal(data); }
    }

    [StructLayout(LayoutKind.Sequential)] private struct AdapterInfo { public uint Handle; public uint LuidLow; public int LuidHigh; public uint Sources; public int Precise; }
    [StructLayout(LayoutKind.Sequential)] private struct EnumAdapters { public uint Count; public nint Adapters; }
    [StructLayout(LayoutKind.Sequential)] private struct QueryInfo { public uint Adapter; public int Type; public nint Data; public uint Size; }

    [DllImport("gdi32.dll")] private static extern int D3DKMTEnumAdapters2(ref EnumAdapters list);
    [DllImport("gdi32.dll")] private static extern int D3DKMTQueryAdapterInfo(ref QueryInfo query);
    [DllImport("gdi32.dll")] private static extern int D3DKMTCloseAdapter(ref uint handle);
}
