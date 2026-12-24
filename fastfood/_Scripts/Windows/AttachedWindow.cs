using Godot;
using System.Linq;

// Base das janelas que abrem coladas em outra, chamada aqui de host. As duas andam e mudam de tamanho juntas.
// Fica à direita do host, ou à esquerda quando não cabe, e nunca sai da tela
public abstract partial class AttachedWindow : PopupWindow
{
    // Janela em que esta está colada, ou nulo quando está fechada
    protected FloatingWindow Host { get; private set; }

    // A inclinação separaria as duas janelas
    protected override float MaxLean => 0f;

    // O lugar e o tamanho são sempre os do host
    protected override bool RemembersPlace => false;

    private bool _isOnLeft;
    private Vector2 _dragOffset;

    // Maior X do host em que esta janela ainda cabe à direita dele
    private float RightLimit => GetViewportRect().Size.X - HalfSize.X - GetOffsetX(false);

    // Menor X do host em que esta janela ainda cabe à esquerda dele
    private float LeftLimit => HalfSize.X - GetOffsetX(true);

    // Fecha e descola do host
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

    // Ajusta o destino do host para esta janela caber em um dos lados
    public Vector2 MakeRoom(Vector2 hostTarget)
    {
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
        if (!Fits(_isOnLeft))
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
        }

        host.MoveToFront();
        Open();
        MatchSize(host);
        _isOnLeft = !IsBetterOnRight();
        host.DragTo(host.GlobalPosition);
    }

    // Solta do host, sem fechar
    private void Detach()
    {
        FloatingWindow host = Host;
        Host = null;
        host?.SetAttached(null);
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
        return new Vector2(Host.GlobalPosition.X + GetOffsetX(left), top);
    }

    // Distância na horizontal entre os centros das duas janelas. O espaço visível é o mesmo do encaixe entre lojas
    private float GetOffsetX(bool left)
    {
        float hostEdge = (left ? Host.VisibleRect.Position.X : Host.VisibleRect.End.X) - Host.GlobalPosition.X;
        float ownEdge = (left ? VisibleRect.End.X : VisibleRect.Position.X) - GlobalPosition.X;
        return hostEdge - ownEdge + (left ? -WindowSettings.SnapGap : WindowSettings.SnapGap);
    }
}
