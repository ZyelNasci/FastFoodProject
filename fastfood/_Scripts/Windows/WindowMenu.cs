using Godot;

// Menu que desce do botão de configuração. Fecha ao clicar fora dele
public partial class WindowMenu : PanelContainer
{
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
        SoundManager.Play(Sfx.Open, 1.3f, -4f);

        // Desce a partir da borda de cima
        Juice juice = Juice.Of(this);
        juice.Pivot = new Vector2(Size.X, 0f);
        juice.GrowFrom(new Vector2(1f, 0f));
    }
}
