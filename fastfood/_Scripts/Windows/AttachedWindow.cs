using Godot;

// Base das janelas que abrem no mesmo lugar de outra, chamada aqui de host. As duas andam e mudam de tamanho juntas.
// Com ReplacesHost, o host some enquanto ela está aberta. Sem ele, ela é um painel que cai da barra do host, como um dropdown,
// e a barra continua à mostra e funcionando
public abstract partial class AttachedWindow : PopupWindow
{
    /// <summary>Ligado, esta janela aparece no lugar do host, com um botão de voltar, em vez de cair da barra dele.</summary>
    [Export] public bool ReplacesHost { get; private set; }

    // Janela em que esta está colada, ou nulo quando está fechada
    protected FloatingWindow Host { get; private set; }

    // A inclinação separaria as duas janelas
    protected override float MaxLean => ReplacesHost ? base.MaxLean : 0f;

    // No lugar do host, estica junto com ele
    public override bool CanStretch => ReplacesHost;

    protected override bool IsSwapping => ReplacesHost && Host is { IsOpen: true };

    // O contorno extra é da moldura, e o painel fica dentro dela
    protected override bool HasRim => ReplacesHost;

    // O painel se recolhe para a barra
    protected override Vector2 ClosedScale => ReplacesHost ? base.ClosedScale : new Vector2(1f, 0f);

    // O lugar e o tamanho são sempre os do host
    protected override bool RemembersPlace => false;

    private Vector2 _dragOffset;

    // Liga o botão de voltar
    public override void _Ready()
    {
        base._Ready();
        if (ReplacesHost)
            GetNode<PixelButton>("TopBar/BackButton").Pressed += Close;
    }

    // Fecha e descola do host. No lugar dele, faz ele aparecer de novo
    public override void Close()
    {
        if (!ReplacesHost)
            HangFromBar();

        base.Close();
        Detach();
    }

    // Ao pegar esta janela, o host também vem para a frente
    public override void StartDragging()
    {
        Host.MoveToFront();
        base.StartDragging();
        _dragOffset = GlobalPosition - Host.GlobalPosition;
    }

    // Arrastar esta janela arrasta o host, que traz ela junto
    public override void DragTo(Vector2 target)
    {
        if (IsDragging && Host != null)
            Host.DragTo(target - _dragOffset);
        else
            base.DragTo(target);
    }

    // Diz se dá para mudar de tamanho. Quem muda é o host, que leva esta junto
    public override bool CanStepSize(int direction)
    {
        return Host != null && Host.CanStepSize(direction);
    }

    // Muda o tamanho do host, que leva esta junto
    public override void StepSize(int direction, Vector2 anchor)
    {
        Host?.StepSize(direction, anchor);
    }

    // Puxar uma beirada desta janela puxa a do host, que leva esta junto
    public override void StartStretching()
    {
        Host?.StartStretching();
    }

    // Repassa o movimento da beirada para o host
    public override void Stretch(Vector2I edges, Vector2 offset)
    {
        Host?.Stretch(edges, offset);
    }

    // Avisa o host que acabou
    public override void StopStretching()
    {
        Host?.StopStretching();
    }

    // Vai para o lugar do host, com os topos alinhados. O painel já é desenhado no lugar certo dentro da janela
    public void FollowHost()
    {
        if (!ReplacesHost)
        {
            GlobalPosition = Host.GlobalPosition;
            return;
        }

        float top = Host.VisibleRect.Position.Y + GlobalPosition.Y - VisibleRect.Position.Y;
        base.DragTo(new Vector2(Host.GlobalPosition.X, top));
    }

    // O painel cai da barra, também ao trocar o que ele mostra
    protected override void AnimateOpening(bool wasOpen)
    {
        if (ReplacesHost)
        {
            base.AnimateOpening(wasOpen);
            return;
        }

        SoundManager.Play(Sfx.Open);
        HangFromBar();
        Juice.GrowFrom(new Vector2(1f, 0f));
    }

    // Prende a borda de cima, para o painel descer e subir a partir dela sem passar do tamanho
    private void HangFromBar()
    {
        Juice.IsCalm = true;
        Juice.Pivot = new Vector2(0f, VisibleTop);
    }

    // Abre colada no host, fechando a janela que estava nele
    protected void AttachTo(FloatingWindow host)
    {
        if (Host != host)
        {
            Detach();
            host.Attached?.Close();
            Host = host;
            host.SetAttached(this);
            if (ReplacesHost)
                (host as PopupWindow)?.SetCovered(true);
        }

        host.MoveToFront();
        Open();
        MatchSize(host);
        host.DragTo(host.GlobalPosition);
    }

    // No lugar do host, fecha os dois
    protected override void OnClosePressed()
    {
        if (ReplacesHost && Host is PopupWindow host)
            host.Close();
        else
            base.OnClosePressed();
    }

    // Solta do host, sem fechar
    private void Detach()
    {
        FloatingWindow host = Host;
        Host = null;
        host?.SetAttached(null);
        if (ReplacesHost)
            (host as PopupWindow)?.SetCovered(false);
    }
}
