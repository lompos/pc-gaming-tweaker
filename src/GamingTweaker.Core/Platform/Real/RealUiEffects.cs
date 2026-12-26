using System.ComponentModel;
using System.Runtime.InteropServices;

namespace GamingTweaker.Core.Platform.Real;

public sealed class RealUiEffects(WriteGuard guard) : IUiEffects
{
    private const uint SaveAndTell = 3; // SPIF_UPDATEINIFILE | SPIF_SENDCHANGE

    private static uint GetCode(UiEffect effect) => effect switch
    {
        UiEffect.WindowAnimation => 0x0048,
        UiEffect.DragFullWindows => 0x0026,
        UiEffect.FontSmoothing => 0x004A,
        UiEffect.MenuAnimation => 0x1002,
        UiEffect.ComboBoxAnimation => 0x1004,
        UiEffect.ListBoxSmoothScrolling => 0x1006,
        UiEffect.SelectionFade => 0x1014,
        UiEffect.ToolTipAnimation => 0x1016,
        UiEffect.CursorShadow => 0x101A,
        UiEffect.DropShadow => 0x1024,
        UiEffect.ClientAreaAnimation => 0x1042,
        _ => throw new ArgumentOutOfRangeException(nameof(effect)),
    };

    public bool Get(UiEffect effect)
    {
        if (effect == UiEffect.WindowAnimation)
        {
            var info = new AnimationInfo { Size = 8 };
            if (!SpiAnimation(GetCode(effect), 8, ref info, 0)) throw new Win32Exception();
            return info.MinAnimate != 0;
        }
        if (!SpiGet(GetCode(effect), 0, out var value, 0)) throw new Win32Exception();
        return value != 0;
    }

    public void Set(UiEffect effect, bool on)
    {
        guard.Demand();
        var flag = on ? 1u : 0u;
        bool ok;
        switch (effect)
        {
            case UiEffect.WindowAnimation:
                var info = new AnimationInfo { Size = 8, MinAnimate = (int)flag };
                ok = SpiAnimation(0x0049, 8, ref info, SaveAndTell);
                break;
            case UiEffect.DragFullWindows: ok = SpiSet(0x0025, flag, 0, SaveAndTell); break;
            case UiEffect.FontSmoothing: ok = SpiSet(0x004B, flag, 0, SaveAndTell); break;
            default: ok = SpiSet(GetCode(effect) + 1, 0, (nint)flag, SaveAndTell); break;
        }
        if (!ok) throw new Win32Exception();
    }

    public MouseAcceleration Mouse
    {
        get
        {
            var values = new int[3];
            if (!SpiMouse(0x0003, 0, values, 0)) throw new Win32Exception();
            return new MouseAcceleration(values[0], values[1], values[2]);
        }
        set
        {
            guard.Demand();
            if (!SpiMouse(0x0004, 0, [value.Threshold1, value.Threshold2, value.Speed], SaveAndTell)) throw new Win32Exception();
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct AnimationInfo { public uint Size; public int MinAnimate; }

    [DllImport("user32.dll", EntryPoint = "SystemParametersInfoW", SetLastError = true)]
    private static extern bool SpiGet(uint action, uint param, out int value, uint save);
    [DllImport("user32.dll", EntryPoint = "SystemParametersInfoW", SetLastError = true)]
    private static extern bool SpiSet(uint action, uint param, nint value, uint save);
    [DllImport("user32.dll", EntryPoint = "SystemParametersInfoW", SetLastError = true)]
    private static extern bool SpiAnimation(uint action, uint param, ref AnimationInfo value, uint save);
    [DllImport("user32.dll", EntryPoint = "SystemParametersInfoW", SetLastError = true)]
    private static extern bool SpiMouse(uint action, uint param, [In, Out] int[] value, uint save);
}
