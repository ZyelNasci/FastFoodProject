using Godot;
using System;
using System.Runtime.InteropServices;

// Autoload. Deixa o clique atravessar a janela onde não há nada do jogo embaixo do mouse
public partial class ClickThroughManager : Node
{
    // Índice do estilo estendido da janela no Windows
    private const int GwlExStyle = -20;

    // Janela em camadas, necessária para o clique poder atravessar
    private const long WsExLayered = 0x00080000;

    // Janela que deixa o clique passar para o que está atrás
    private const long WsExTransparent = 0x00000020;

    // Grupo dos controles de interface que seguram o clique, mesmo fora das áreas de física
    public const string UiGroup = "MouseBlockerUI";

    // Mantém a janela clicável mesmo com o mouse fora dos objetos, como durante um arrasto
    public bool KeepClickable { get; set; }

    private IntPtr _window;
    private readonly PhysicsPointQueryParameters2D _query = new()
    {
        CollisionMask = PhysicsLayers.Draggable | PhysicsLayers.MouseBlocker,
        CollideWithAreas = true,
        CollideWithBodies = false
    };

    // Lê uma propriedade da janela no Windows
    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
    private static extern IntPtr GetWindowLongPtr(IntPtr window, int index);

    // Muda uma propriedade da janela no Windows
    [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")]
    private static extern IntPtr SetWindowLongPtr(IntPtr window, int index, IntPtr value);

    // Guarda a janela do jogo. Fora do Windows, ou sem janela, o recurso fica desligado
    public override void _Ready()
    {
        if (DisplayServer.GetName() == "Windows")
            _window = (IntPtr)DisplayServer.WindowGetNativeHandle(DisplayServer.HandleType.WindowHandle);

        SetPhysicsProcess(_window != IntPtr.Zero);
    }

    // Confere a cada passo da física se o mouse está sobre algo do jogo
    public override void _PhysicsProcess(double delta)
    {
        SetClickThrough(!KeepClickable && !IsMouseOverGame());
    }

    // Diz se há um objeto do jogo embaixo do mouse
    private bool IsMouseOverGame()
    {
        Window window = GetWindow();
        Vector2 mouse = DisplayServer.MouseGetPosition() - window.Position;
        Vector2 position = (window.GetFinalTransform() * window.CanvasTransform).AffineInverse() * mouse;
        if (IsOverUi(position)) return true;

        _query.Position = position;

        return window.World2D.DirectSpaceState.IntersectPoint(_query, 1).Count > 0;
    }

    // Diz se há um controle de interface do grupo, visível, nesta posição
    private bool IsOverUi(Vector2 position)
    {
        foreach (Node node in GetTree().GetNodesInGroup(UiGroup))
        {
            if (node is Control control && control.IsVisibleInTree() && control.GetGlobalRect().HasPoint(position))
                return true;
        }

        return false;
    }

    // Liga ou desliga o clique que atravessa, só quando o estado da janela é outro
    private void SetClickThrough(bool enabled)
    {
        long current = GetWindowLongPtr(_window, GwlExStyle).ToInt64();
        long desired = current | WsExLayered;
        desired = enabled ? desired | WsExTransparent : desired & ~WsExTransparent;

        if (desired != current)
            SetWindowLongPtr(_window, GwlExStyle, (IntPtr)desired);
    }
}
