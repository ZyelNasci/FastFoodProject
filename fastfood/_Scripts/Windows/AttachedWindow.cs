using Godot;
using System.Collections.Generic;
using System.Linq;

// Base das janelas coladas em outra, chamada aqui de host. As duas andam e mudam de tamanho juntas.
// Fica ao lado do host, à direita ou à esquerda, sem nunca cobrir outra janela. Sem espaço livre dos dois lados, vira um painel
// que cai da barra do host, como um dropdown, e a barra continua à mostra e funcionando.
// Com ReplacesHost, o host some e ela aparece no lugar dele
public abstract partial class AttachedWindow : PopupWindow
{
    /// <summary>Ligado, esta janela aparece no lugar do host, com um botão de voltar, em vez de ao lado dele.</summary>
    [Export] public bool ReplacesHost { get; private set; }

    /// <summary>Imagem do painel, quando ela fica por cima do host.</summary>
    [Export] public Texture2D OverTexture { get; private set; }

    /// <summary>Área que bloqueia o mouse no painel.</summary>
    [Export] public Shape2D OverShape { get; private set; }

    /// <summary>Centro da área que bloqueia o mouse no painel.</summary>
    [Export] public Vector2 OverShapePosition { get; private set; }

    /// <summary>Lugar de cada parte no painel: o nome do nó e as bordas esquerda, de cima, direita e de baixo. Ao lado do host, vale o da cena.</summary>
    [Export] public Godot.Collections.Dictionary<string, Vector4> OverOffsets { get; private set; } = new();

    // Janela em que esta está colada, ou nulo quando está fechada
    protected FloatingWindow Host { get; private set; }

    // Diz se ela está por cima do host, como um painel
    public bool IsOver => !ReplacesHost && _place == AttachedPlace.Over;

    // Moldura de quando ela fica ao lado do host
    protected virtual Texture2D SideTexture => _sideTexture;

    // A inclinação separaria as duas janelas
    protected override float MaxLean => ReplacesHost ? base.MaxLean : 0f;

    // No lugar do host, estica junto com ele
    public override bool CanStretch => ReplacesHost;

    protected override bool IsSwapping => ReplacesHost && Host is { IsOpen: true };

    // O contorno extra é da moldura, e o painel fica dentro dela
    protected override bool HasRim => !IsOver;

    // O painel se recolhe para a barra
    protected override Vector2 ClosedScale => IsOver ? new Vector2(1f, 0f) : base.ClosedScale;

    // O lugar e o tamanho são sempre os do host
    protected override bool RemembersPlace => false;

    private AttachedPlace _place;
    private Vector2 _dragOffset;

    // Como a cena vem montada, que é como ela fica ao lado do host
    private readonly Dictionary<string, Vector4> _sideOffsets = new();
    private Texture2D _sideTexture;
    private Shape2D _sideShape;
    private Vector2 _sideShapePosition;

    // Liga o botão de voltar, ou guarda como a cena vem montada
    public override void _Ready()
    {
        base._Ready();
        if (ReplacesHost)
        {
            GetNode<PixelButton>("TopBar/BackButton").Pressed += Close;
            return;
        }

        _sideTexture = Sprite.Texture;
        _sideShape = Blocker.Shape;
        _sideShapePosition = Blocker.GetParent<Node2D>().Position;
        foreach (string part in OverOffsets.Keys)
            _sideOffsets[part] = GetOffsets(GetNode<Control>(part));
    }

    // Troca de lugar quando outra janela chega onde esta está, ou quando abre espaço ao lado
    public override void _Process(double delta)
    {
        base._Process(delta);
        if (Host != null && !ReplacesHost)
            FollowHost();
    }

    // Colada, passa de um monitor para o outro junto com o host
    public override bool CanCrossScreens => base.CanCrossScreens || Host is { CanCrossScreens: true };

    // Fecha e descola do host. No lugar dele, faz ele aparecer de novo
    public override void Close()
    {
        if (IsOver)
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

    // Ao soltar, o host é que se encaixa no monitor, e leva esta junto
    public override void StopDragging()
    {
        base.StopDragging();
        Host?.SettleOnScreen();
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

    // Vai para o lado do host, com os topos alinhados, ou para o lugar dele. O painel já é desenhado no lugar certo dentro da janela
    public void FollowHost()
    {
        if (ReplacesHost)
        {
            float top = Host.VisibleRect.Position.Y + GlobalPosition.Y - VisibleRect.Position.Y;
            base.DragTo(new Vector2(Host.GlobalPosition.X, top));
            return;
        }

        AttachedPlace place = ChoosePlace();
        if (place != _place)
        {
            ApplyPlace(place);
            AnimatePlace();
        }

        GlobalPosition = IsOver ? Host.GlobalPosition : GlobalPosition + GetSideRect(_place).Position - VisibleRect.Position;
    }

    // O painel cai da barra, também ao trocar o que ele mostra
    protected override void AnimateOpening(bool wasOpen)
    {
        if (!IsOver)
        {
            Juice.IsCalm = false;
            base.AnimateOpening(wasOpen);
            return;
        }

        SoundManager.Play(Sfx.Open);
        AnimatePlace();
    }

    // Mostra a janela chegando no lugar: o painel cai da barra, e ao lado ela cresce
    private void AnimatePlace()
    {
        if (IsOver)
        {
            HangFromBar();
            Juice.GrowFrom(new Vector2(1f, 0f));
            return;
        }

        Juice.IsCalm = false;
        Juice.Pivot = Middle;
        Juice.PopIn(0f, 0.88f);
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
        MatchSize(host);
        if (!ReplacesHost)
            ApplyPlace(ChoosePlace());

        Open();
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

    // Escolhe o lugar: continua no lado em que está, se ele serve. Senão, o direito, o esquerdo ou por cima do host
    private AttachedPlace ChoosePlace()
    {
        if (_place != AttachedPlace.Over && IsFree(_place)) return _place;
        if (IsFree(AttachedPlace.Right)) return AttachedPlace.Right;

        return IsFree(AttachedPlace.Left) ? AttachedPlace.Left : AttachedPlace.Over;
    }

    // Diz se neste lado do host ela cabe na tela e não cobre nenhuma outra janela
    private bool IsFree(AttachedPlace side)
    {
        // A medida é sempre a de quando ela fica ao lado, mesmo que agora seja um painel
        Rect2 area = GetSideRect(side);
        if (!Screens.At(Host.VisibleRect).Encloses(area)) return false;

        return !GetParent().GetChildren().OfType<FloatingWindow>()
            .Any(window => window != this && window != Host && window.IsOpen && window.VisibleRect.Intersects(area));
    }

    // Área que ela ocupa na tela em um dos lados do host. O espaço entre as duas é o mesmo do encaixe entre lojas
    private Rect2 GetSideRect(AttachedPlace side)
    {
        Rect2 host = Host.VisibleRect;
        Vector2 size = GetVisibleSize(SideTexture);
        float gap = WindowSettings.SnapGap;
        float x = side == AttachedPlace.Left ? host.Position.X - gap - size.X : host.End.X + gap;
        return new Rect2(x, host.Position.Y, size);
    }

    // Monta a janela para um lugar: a imagem, a área que bloqueia o mouse e onde fica cada parte
    private void ApplyPlace(AttachedPlace place)
    {
        _place = place;
        SetTexture(IsOver ? OverTexture : SideTexture);
        Blocker.Shape = IsOver ? OverShape : _sideShape;
        Blocker.GetParent<Node2D>().Position = IsOver ? OverShapePosition : _sideShapePosition;

        // O painel não tem barra para arrastar
        GetNode<CollisionShape2D>("CollisionShape2D").Disabled = IsOver;
        foreach (string part in OverOffsets.Keys)
            SetOffsets(GetNode<Control>(part), IsOver ? OverOffsets[part] : _sideOffsets[part]);

        OnPlaceChanged();
    }

    // Para cada janela ajustar o próprio conteúdo ao lugar novo
    protected virtual void OnPlaceChanged()
    {
    }

    // Troca a moldura de quando ela está ao lado, depois de mudar a skin do host
    protected void RefreshTexture()
    {
        if (!IsOver)
            SetTexture(SideTexture);
    }

    // Área que bloqueia o mouse no corpo da janela
    private CollisionShape2D Blocker => GetNode<CollisionShape2D>("MouseBlocker/CollisionShape2D");

    // Lê as bordas de uma parte da janela
    private static Vector4 GetOffsets(Control part)
    {
        return new Vector4(part.OffsetLeft, part.OffsetTop, part.OffsetRight, part.OffsetBottom);
    }

    // Muda as bordas de uma parte da janela
    private static void SetOffsets(Control part, Vector4 offsets)
    {
        part.OffsetLeft = offsets.X;
        part.OffsetTop = offsets.Y;
        part.OffsetRight = offsets.Z;
        part.OffsetBottom = offsets.W;
    }
}
