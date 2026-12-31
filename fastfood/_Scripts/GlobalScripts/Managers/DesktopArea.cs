using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

// Lê os monitores, a janela e o mouse em pixels de verdade. O Godot recebe do Windows medidas ajustadas à escala do monitor principal,
// que ficam erradas quando cada monitor tem uma escala, como 100% e 125%. Fora do Windows, usa as medidas do Godot
public static class DesktopArea
{
    // Modo em que o Windows responde sem ajustar as medidas à escala
    private static readonly IntPtr PerMonitorAware = -4;

    // Marca do monitor principal
    private const uint PrimaryMonitor = 1;

    // Move a janela sem mudar a ordem nem o foco
    private const uint KeepOrderAndFocus = 0x0004 | 0x0010;

    [StructLayout(LayoutKind.Sequential)]
    private struct NativeRect
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;

        // Converte para a área do Godot
        public readonly Rect2I ToRect()
        {
            return new Rect2I(Left, Top, Right - Left, Bottom - Top);
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MonitorInfo
    {
        public int Size;
        public NativeRect Monitor;
        public NativeRect Work;
        public uint Flags;
    }

    private delegate bool MonitorCallback(IntPtr monitor, IntPtr context, IntPtr area, IntPtr data);

    [DllImport("user32.dll")]
    private static extern IntPtr SetThreadDpiAwarenessContext(IntPtr context);

    [DllImport("user32.dll")]
    private static extern bool EnumDisplayMonitors(IntPtr context, IntPtr clip, MonitorCallback callback, IntPtr data);

    [DllImport("user32.dll", EntryPoint = "GetMonitorInfoW")]
    private static extern bool GetMonitorInfo(IntPtr monitor, ref MonitorInfo info);

    [DllImport("user32.dll")]
    private static extern bool GetWindowRect(IntPtr window, out NativeRect area);

    [DllImport("user32.dll")]
    private static extern bool GetCursorPos(out Vector2I position);

    [DllImport("user32.dll")]
    private static extern bool SetWindowPos(IntPtr window, IntPtr after, int x, int y, int width, int height, uint flags);

    private static bool IsWindows => DisplayServer.GetName() == "Windows";

    private static IntPtr Window => (IntPtr)DisplayServer.WindowGetNativeHandle(DisplayServer.HandleType.WindowHandle);

    // Área livre de cada monitor, sem a barra de tarefas, com o principal primeiro
    public static List<Rect2I> FindScreens()
    {
        if (!IsWindows)
        {
            int main = DisplayServer.GetPrimaryScreen();
            return Enumerable.Range(0, DisplayServer.GetScreenCount()).OrderBy(index => index == main ? 0 : 1)
                .Select(index => DisplayServer.ScreenGetUsableRect(index)).Where(area => area.HasArea()).ToList();
        }

        var screens = new List<(Rect2I Area, bool IsMain)>();
        Measure(() => EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, (monitor, _, _, _) =>
        {
            var info = new MonitorInfo { Size = Marshal.SizeOf<MonitorInfo>() };
            if (GetMonitorInfo(monitor, ref info))
                screens.Add((info.Work.ToRect(), (info.Flags & PrimaryMonitor) != 0));

            return true;
        }, IntPtr.Zero));
        return screens.OrderBy(screen => screen.IsMain ? 0 : 1).Select(screen => screen.Area).ToList();
    }

    // Lugar e tamanho da janela do jogo
    public static Rect2I GetWindowArea()
    {
        if (!IsWindows) return new Rect2I(DisplayServer.WindowGetPosition(), DisplayServer.WindowGetSize());

        return Measure(() =>
        {
            GetWindowRect(Window, out NativeRect area);
            return area.ToRect();
        });
    }

    // Põe a janela do jogo num lugar, com um tamanho
    public static void PlaceWindow(Rect2I area)
    {
        if (IsWindows)
        {
            Measure(() => SetWindowPos(Window, IntPtr.Zero, area.Position.X, area.Position.Y, area.Size.X, area.Size.Y, KeepOrderAndFocus));
            return;
        }

        DisplayServer.WindowSetPosition(area.Position);
        DisplayServer.WindowSetSize(area.Size);
    }

    // Lugar do mouse dentro da janela, nos pixels em que o Godot desenha ela
    public static Vector2 GetMouseInWindow()
    {
        if (!IsWindows) return DisplayServer.MouseGetPosition() - DisplayServer.WindowGetPosition();

        Vector2I mouse = Measure(() =>
        {
            GetCursorPos(out Vector2I position);
            return position;
        });
        return (mouse - GetWindowArea().Position) / GetWindowScale();
    }

    // Quantos pixels do monitor cada pixel do Godot ocupa. Só não é 1 quando o Windows amplia ou reduz a janela inteira
    public static Vector2 GetWindowScale()
    {
        Vector2 drawn = DisplayServer.WindowGetSize();
        Vector2 real = GetWindowArea().Size;
        return drawn.X > 0f && drawn.Y > 0f && real.X > 0f && real.Y > 0f ? real / drawn : Vector2.One;
    }

    // Pergunta algo ao Windows sem o ajuste de escala
    private static T Measure<T>(Func<T> ask)
    {
        IntPtr old = SetThreadDpiAwarenessContext(PerMonitorAware);
        try
        {
            return ask();
        }
        finally
        {
            SetThreadDpiAwarenessContext(old);
        }
    }
}
