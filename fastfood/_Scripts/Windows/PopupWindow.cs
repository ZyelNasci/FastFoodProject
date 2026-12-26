using Godot;

// Base das janelas que abrem e fecham. Começa escondida e tem um botão de fechar na barra de cima
public partial class PopupWindow : FloatingWindow
{
    // Duração da animação de fechar, em segundos
    private const float CloseDuration = 0.1f;

    // Ao fechar, já fica falso no começo da animação
    public override bool IsOpen => _isOpen;

    // Diz se esta janela está trocando de lugar com outra que continua aberta. A troca é na hora, sem animação de abrir ou fechar
    protected virtual bool IsSwapping => false;

    // Tamanho para onde a janela vai ao fechar, enquanto some
    protected virtual Vector2 ClosedScale => Vector2.One * 0.8f;

    private bool _isOpen;
    private bool _isCovered;
    private Tween _closing;

    // Liga o botão de fechar e começa escondida
    public override void _Ready()
    {
        base._Ready();
        GetNode<PixelButton>("TopBar/CloseButton").Pressed += OnClosePressed;
        Close();
    }

    // Abre na frente das outras janelas
    public virtual void Open()
    {
        MoveToFront();
        Attached?.MoveToFront();
        SetOpen(true);
    }

    // Fecha a janela, e a que está colada nela
    public virtual void Close()
    {
        SetOpen(false);
        Attached?.Close();
    }

    // Esconde esta janela enquanto outra ocupa o lugar dela, ou mostra de novo. Ela continua contando como aberta
    public void SetCovered(bool covered)
    {
        _isCovered = covered;
        if (!_isOpen) return;

        Visible = !covered;
        ProcessMode = covered ? ProcessModeEnum.Disabled : ProcessModeEnum.Inherit;
    }

    // O que o botão de fechar faz
    protected virtual void OnClosePressed()
    {
        Close();
    }

    // Mostra ou esconde a janela. Desligar o processamento também tira as áreas dela da física
    private void SetOpen(bool open)
    {
        bool wasOpen = _isOpen;
        _isOpen = open;
        ProcessMode = open ? ProcessModeEnum.Inherit : ProcessModeEnum.Disabled;

        if (open)
            ShowOpening(wasOpen);
        else if (wasOpen && !_isCovered && !IsSwapping)
            ShowClosing();
        else if (_closing == null)
            Hide();
    }

    // Mostra a janela, com a animação dela
    private void ShowOpening(bool wasOpen)
    {
        _closing?.Kill();
        _closing = null;
        Show();
        Modulate = Colors.White;
        Juice.HoldScale(Vector2.One);
        if (!IsSwapping)
            AnimateOpening(wasOpen);
    }

    // Cresce até o tamanho normal. Se já estava aberta, só dá um pulinho
    protected virtual void AnimateOpening(bool wasOpen)
    {
        Juice.Pivot = Middle;
        if (wasOpen)
        {
            Juice.Punch(0.03f);
            return;
        }

        SoundManager.Play(Sfx.Open);
        Juice.PopIn(0f, 0.88f);
    }

    // Encolhe e some. A janela já não recebe cliques durante a animação
    private void ShowClosing()
    {
        SoundManager.Play(Sfx.Close);
        Juice.HoldScale(ClosedScale);

        // O processamento da janela já está desligado, então a animação precisa rodar mesmo assim
        _closing = CreateTween().SetPauseMode(Tween.TweenPauseMode.Process);
        _closing.TweenProperty(this, "modulate:a", 0f, CloseDuration);
        _closing.TweenCallback(Callable.From(FinishClosing));
    }

    // Esconde no fim da animação e deixa tudo pronto para abrir de novo
    private void FinishClosing()
    {
        _closing = null;
        Hide();
        Juice.HoldScale(Vector2.One);
    }
}
