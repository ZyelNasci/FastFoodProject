using Godot;
using System.Linq;

// Base das janelas que abrem coladas em outra, chamada aqui de host. As duas andam e mudam de tamanho juntas.
// Fica à direita do host, ou à esquerda quando não cabe, e nunca sai da tela. Com ReplacesHost, ocupa o lugar dele
public abstract partial class AttachedWindow : PopupWindow
{
    /// <summary>Ligado, esta janela aparece no lugar do host, com um botão de voltar, em vez de ao lado dele.</summary>
    [Export] public bool ReplacesHost { get; private set; }

    // Janela em que esta está colada, ou nulo quando está fechada
    protected FloatingWindow Host { get; private set; }

    // A inclinação separaria as duas janelas
    protected override float MaxLean => ReplacesHost ? base.MaxLean : 0f;

    // No lugar do host, estica junto com ele
    public override bool CanStretch => ReplacesHost;

    protected override bool IsSwapping => ReplacesHost && Host is { IsOpen: true };

    // O lugar e o tamanho são sempre os do host
    protected override bool RemembersPlace => false;

    private bool _isOnLeft;
    private Vector2 _dragOffset;

    // Maior X do host em que esta janela ainda cabe à direita dele
    private float RightLimit => GetViewportRect().Size.X - HalfSize.X - GetOffsetX(false);

    // Menor X do host em que esta janela ainda cabe à esquerda dele
    private float LeftLimit => HalfSize.X - GetOffsetX(true);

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

    // Diz se dá para mudar de tamanho. No lugar do host, quem muda é ele, que leva esta junto
    public override bool CanStepSize(int direction)
    {
        return ReplacesHost && Host != null ? Host.CanStepSize(direction) : base.CanStepSize(direction);
    }

    // Muda de tamanho. No lugar do host, quem muda é ele, que leva esta junto
    public override void StepSize(int direction, Vector2 anchor)
    {
        if (ReplacesHost && Host != null)
            Host.StepSize(direction, anchor);
        else
            base.StepSize(direction, anchor);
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

    // Ajusta o destino do host para esta janela caber em um dos lados
    public Vector2 MakeRoom(Vector2 hostTarget)
    {
        // No lugar do host, as duas têm o mesmo tamanho
        if (ReplacesHost) return hostTarget;

        // Durante o arrasto por esta janela, ela não troca de lado, para não fugir do mouse
        if (IsDragging)
            return new Vector2(_isOnLeft ? Mathf.Max(hostTarget.X, LeftLimit) : Mathf.Min(hostTarget.X, RightLimit), hostTarget.Y);

        if (hostTarget.X <= RightLimit || hostTarget.X >= LeftLimit) return hostTarget;

        bool isRightCloser = hostTarget.X - RightLimit < LeftLimit - hostTarget.X;
        return new Vector2(isRightCloser ? RightLimit : LeftLimit, hostTarget.Y);
    }

    // Vai para o lado do host, com os topos alinhados. Troca de lado quando não cabe mais no atual
    public void FollowHost()
    {
        if (!ReplacesHost && !Fits(_isOnLeft))
            _isOnLeft = !_isOnLeft;

        base.DragTo(GetPlace(_isOnLeft));
    }

    // Abre colada no host, no lugar da janela que estava lá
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
        _isOnLeft = !ReplacesHost && !IsBetterOnRight();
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

    // Escolhe o lado ao abrir: o direito, a não ser que ele não caiba ou só ele esteja ocupado por outra janela
    private bool IsBetterOnRight()
    {
        if (!Fits(false)) return false;

        return !Fits(true) || !IsOccupied(false) || IsOccupied(true);
    }

    // Diz se esta janela cabe na tela neste lado do host
    private bool Fits(bool left)
    {
        // A folga evita trocar de lado por arredondamento
        const float tolerance = 0.01f;
        return left ? Host.GlobalPosition.X >= LeftLimit - tolerance : Host.GlobalPosition.X <= RightLimit + tolerance;
    }

    // Diz se há outra janela aberta neste lado do host
    private bool IsOccupied(bool left)
    {
        var area = new Rect2(GetPlace(left) + VisibleRect.Position - GlobalPosition, VisibleRect.Size);
        return GetParent().GetChildren().OfType<FloatingWindow>()
            .Any(window => window != this && window != Host && window.IsOpen && window.VisibleRect.Intersects(area));
    }

    // Calcula a posição desta janela em um dos lados do host
    private Vector2 GetPlace(bool left)
    {
        float top = Host.VisibleRect.Position.Y + GlobalPosition.Y - VisibleRect.Position.Y;
        return new Vector2(Host.GlobalPosition.X + (ReplacesHost ? 0f : GetOffsetX(left)), top);
    }

    // Distância na horizontal entre os centros das duas janelas. O espaço visível é o mesmo do encaixe entre lojas
    private float GetOffsetX(bool left)
    {
        float hostEdge = (left ? Host.VisibleRect.Position.X : Host.VisibleRect.End.X) - Host.GlobalPosition.X;
        float ownEdge = (left ? VisibleRect.End.X : VisibleRect.Position.X) - GlobalPosition.X;
        return hostEdge - ownEdge + (left ? -WindowSettings.SnapGap : WindowSettings.SnapGap);
    }
}
