using Godot;
using System;
using System.Runtime.InteropServices;

// Segura a janela do jogo na tela, na frente das outras, mesmo quando o Windows tenta esconder ela, como no Windows + D
public class WindowKeeper
{
    // Índice e valor do estilo de janela sempre na frente
    private const int GwlExStyle = -20;
    private const long WsExTopmost = 0x00000008;

    // Mostra a janela sem tirar o foco do programa em uso
    private const int ShowWithoutFocus = 4;

    // Vai para a frente sem mudar de lugar, de tamanho nem de foco
    private static readonly IntPtr Topmost = -1;
    private const uint KeepPlaceAndFocus = 0x0001 | 0x0002 | 0x0010;

    // Tempo em que o jogo insiste em ficar na frente depois de o foco mudar, em milissegundos. Outro programa que também fica
    // sempre na frente pode subir um pouco depois de receber o foco, como na volta do Windows + D
    private const ulong InsistTime = 1500;

    private readonly IntPtr _window;
    private IntPtr _lastFocused;
    private ulong _insistUntil;

    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr window, int command);

    [DllImport("user32.dll")]
    private static extern bool SetWindowPos(IntPtr window, IntPtr after, int x, int y, int width, int height, uint flags);

    [DllImport("user32.dll")]
    private static extern bool IsWindowVisible(IntPtr window);

    [DllImport("user32.dll")]
    private static extern bool IsIconic(IntPtr window);

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();


    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
    private static extern IntPtr GetWindowLongPtr(IntPtr window, int index);

    // Guarda a janela do jogo. Fora do Windows, ou sem janela, não faz nada
    public WindowKeeper()
    {
        if (DisplayServer.GetName() == "Windows")
            _window = (IntPtr)DisplayServer.WindowGetNativeHandle(DisplayServer.HandleType.WindowHandle);
    }

    // Confere a janela e desfaz o que tirou ela da tela. Chamado a cada quadro
    public void Check()
    {
        if (_window == IntPtr.Zero) return;

        bool isHidden = IsIconic(_window) || !IsWindowVisible(_window);
        bool isTopmost = (GetWindowLongPtr(_window, GwlExStyle).ToInt64() & WsExTopmost) != 0;
        IntPtr focused = GetForegroundWindow();
        if (focused != _lastFocused)
        {
            _lastFocused = focused;
            _insistUntil = Time.GetTicksMsec() + InsistTime;
        }

        if (!isHidden && isTopmost && Time.GetTicksMsec() > _insistUntil) return;

        if (isHidden)
            ShowWindow(_window, ShowWithoutFocus);

        SetWindowPos(_window, Topmost, 0, 0, 0, 0, KeepPlaceAndFocus);
    }
}
