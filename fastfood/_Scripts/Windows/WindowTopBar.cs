using Godot;

// Barra de cima de uma janela, com os botões de diminuir e aumentar
public partial class WindowTopBar : Control
{
    protected FloatingWindow Window { get; private set; }

    private PixelButton _decrease;
    private PixelButton _increase;

    // Liga os botões à janela
    public override void _Ready()
    {
        Window = GetParent<FloatingWindow>();
        _decrease = GetNode<PixelButton>("DecreaseButton");
        _increase = GetNode<PixelButton>("IncreaseButton");

        _decrease.Pressed += () => Window.StepSize(-1, _decrease.GetGlobalRect().GetCenter());
        _increase.Pressed += () => Window.StepSize(1, _increase.GetGlobalRect().GetCenter());

        Window.Resized += UpdateButtons;
        Window.AttachedChanged += UpdateButtons;
        Window.Ready += UpdateButtons;
    }

    // Passa a acompanhar o tamanho da tela
    public override void _EnterTree()
    {
        GetViewport().SizeChanged += UpdateButtons;
    }

    // Deixa de acompanhar o tamanho da tela
    public override void _ExitTree()
    {
        GetViewport().SizeChanged -= UpdateButtons;
    }

    // Desliga os botões de tamanho quando não há para onde ir
    private void UpdateButtons()
    {
        // A tela pode mudar de tamanho antes de a barra e a janela estarem prontas
        if (Window == null || !Window.IsNodeReady()) return;

        _decrease.SetEnabled(Window.CanStepSize(-1));
        _increase.SetEnabled(Window.CanStepSize(1));
    }
}
