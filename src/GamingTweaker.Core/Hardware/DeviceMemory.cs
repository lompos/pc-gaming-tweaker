using System.Runtime.InteropServices;

namespace GamingTweaker.Core.Hardware;

/// <summary>
/// Größtes Speicherfenster eines Geräts. WMI lässt große 64-Bit-Fenster weg, der Konfigurationsmanager nennt sie.
/// </summary>
internal static class DeviceMemory
{
    private const uint Allocated = 2, Memory = 1, LargeMemory = 7;

    public static ulong? LargestWindow(string pnpId)
    {
        if (CM_Locate_DevNodeW(out var node, pnpId, 0) != 0 || CM_Get_First_Log_Conf(out var config, node, Allocated) != 0) return null;
        ulong? largest = null;
        var current = config;
        try
        {
            while (CM_Get_Next_Res_Des(out var next, current, 0, out var type, 0) == 0)
            {
                if (current != config) CM_Free_Res_Des_Handle(current);
                current = next;
                if (type is not (Memory or LargeMemory) || CM_Get_Res_Des_Data_Size(out var size, current, 0) != 0 || size < 24) continue;
                var buffer = new byte[size];
                if (CM_Get_Res_Des_Data(current, buffer, size, 0) != 0) continue;
                // Beide Beschreibungen beginnen gleich: Anzahl, Art, Anfang (8 Byte), Ende (8 Byte).
                var start = BitConverter.ToUInt64(buffer, 8);
                var end = BitConverter.ToUInt64(buffer, 16);
                if (end > start) largest = Math.Max(largest ?? 0, end - start + 1);
            }
        }
        finally
        {
            if (current != config) CM_Free_Res_Des_Handle(current);
            CM_Free_Log_Conf_Handle(config);
        }
        return largest;
    }

    [DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode)] private static extern uint CM_Locate_DevNodeW(out uint node, string id, uint flags);
    [DllImport("cfgmgr32.dll")] private static extern uint CM_Get_First_Log_Conf(out nint config, uint node, uint flags);
    [DllImport("cfgmgr32.dll")] private static extern uint CM_Get_Next_Res_Des(out nint next, nint current, uint wanted, out uint type, uint flags);
    [DllImport("cfgmgr32.dll")] private static extern uint CM_Get_Res_Des_Data_Size(out uint size, nint descriptor, uint flags);
    [DllImport("cfgmgr32.dll")] private static extern uint CM_Get_Res_Des_Data(nint descriptor, byte[] buffer, uint size, uint flags);
    [DllImport("cfgmgr32.dll")] private static extern uint CM_Free_Res_Des_Handle(nint descriptor);
    [DllImport("cfgmgr32.dll")] private static extern uint CM_Free_Log_Conf_Handle(nint config);
}
