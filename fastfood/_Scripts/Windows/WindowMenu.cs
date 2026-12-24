using Godot;

// Menu que desce do botão de configuração. Fecha ao clicar fora dele
public partial class WindowMenu : PanelContainer
{
    /// <summary>Duração da animação de descer, em segundos.</summary>
    [Export] public float OpenDuration { get; private set; } = 0.12f;

    private Control _opener;

    // Começa fechado
    public override void _Ready()
    {
        Hide();
    }

    // Diz se o ponto está no controle e não está coberto por outra janela
    public override bool _HasPoint(Vector2 point)
    {
        return new Rect2(Vector2.Zero, Size).HasPoint(point) && !PointerPicker.IsCovered(this, GetGlobalTransform() * point);
    }

    // Fecha quando o clique é fora do menu e do botão que o abriu
    public override void _Input(InputEvent @event)
    {
        if (!Visible || @event is not InputEventMouseButton { Pressed: true } button) return;

        Vector2 position = GetCanvasTransform().AffineInverse() * button.Position;
        if (!GetGlobalRect().HasPoint(position) && !_opener.GetGlobalRect().HasPoint(position))
            Hide();
    }

    // Fecha quando a janela do jogo perde o foco
    public override void _Notification(int what)
    {
        if (what == NotificationApplicationFocusOut)
            Hide();
    }

    // Abre ou fecha o menu. O opener é o botão que controla ele
    public void Toggle(Control opener)
    {
        _opener = opener;
        if (Visible)
        {
            Hide();
            return;
        }

        Show();
        Scale = new Vector2(1f, 0f);
        CreateTween().TweenProperty(this, "scale", Vector2.One, OpenDuration);
    }
}
