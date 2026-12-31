using Godot;
using System.Collections.Generic;

// Área que mostra só uma parte de um conteúdo maior que ela, o primeiro filho. Dá para arrastar o conteúdo com o mouse, até pegando em cima de um botão dele.
// Botões de seta nas beiradas aparecem só para os lados em que ainda há mais, e movem o conteúdo para lá. Segurar continua movendo
// A roda do mouse e o botão ZoomButton afastam o conteúdo um nível, para ver ele quase inteiro
public partial class PanView : Control
{
    // Distância que o mouse anda, em pixels da janela, até um clique virar um arrasto
    private const float DragThreshold = 4f;

    // Parte da área que cada aperto numa seta anda
    private const float ArrowStep = 0.4f;

    // Lados das setas, com o nome do botão de cada um
    private static readonly Dictionary<string, Vector2> ArrowSides = new()
    {
        ["PanLeft"] = Vector2.Left,
        ["PanRight"] = Vector2.Right,
        ["PanUp"] = Vector2.Up,
        ["PanDown"] = Vector2.Down
    };

    /// <summary>Tempo que cada aperto numa seta leva para mover, em segundos.</summary>
    [Export] public float ArrowDuration { get; private set; } = 0.25f;

    /// <summary>Tempo que o zoom leva, em segundos.</summary>
    [Export] public float ZoomDuration { get; private set; } = 0.15f;

    /// <summary>Imagem do botão que afasta.</summary>
    [Export] public Texture2D ZoomOutTexture { get; private set; }

    /// <summary>Imagem do botão que volta ao normal.</summary>
    [Export] public Texture2D ZoomInTexture { get; private set; }

    // Parte do conteúdo que precisa dar para ver, contando do ponto 0, 0 dele
    public Rect2 ContentArea { get; set; }

    // Diz se o último clique virou um arrasto. Continua ligado enquanto o botão solto é tratado, para ele não contar como clique
    public bool WasDragged { get; private set; }

    private ClickThroughManager _clickThrough;
    private Control _content;
    private readonly Dictionary<PixelButton, Vector2> _arrows = new();
    private Tween _gliding;
    private PixelButton _zoomButton;
    private Tween _zooming;
    private bool _isZoomedOut;
    private bool _isHeld;
    private Vector2 _grabMouse;
    private Vector2 _grabContent;

    // Prepara o conteúdo, as setas e a lupa
    public override void _Ready()
    {
        _clickThrough = GetNode<ClickThroughManager>("/root/ClickThroughManager");
        _content = GetChild<Control>(0);
        foreach (var (name, side) in ArrowSides)
        {
            var arrow = GetNode<PixelButton>(name);
            _arrows[arrow] = side;
            arrow.ButtonDown += () => Glide(arrow);
        }

        _zoomButton = GetNode<PixelButton>("ZoomButton");
        _zoomButton.Pressed += () => SetZoomedOut(!_isZoomedOut, Size / 2f);
    }

    // Pega, move e solta o conteúdo
    public override void _GuiInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton { ButtonIndex: MouseButton.Left } button)
        {
            if (button.Pressed)
                Grab(button.GlobalPosition);
            else
                Release();
        }
        else if (@event is InputEventMouseMotion motion && _isHeld)
            Follow(motion.GlobalPosition);
        else if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.WheelUp or MouseButton.WheelDown } wheel)
            SetZoomedOut(wheel.ButtonIndex == MouseButton.WheelDown, GetGlobalTransform().AffineInverse() * (GetCanvasTransform().AffineInverse() * wheel.GlobalPosition));
    }

    // Solta se a janela do jogo perder o foco ou se a tela fechar no meio do arrasto
    public override void _Notification(int what)
    {
        if (what == NotificationApplicationFocusOut || (what == NotificationVisibilityChanged && !IsVisibleInTree()))
            Release();
    }

    // Diz se o ponto está na área e não está coberto por outra janela
    public override bool _HasPoint(Vector2 point)
    {
        return new Rect2(Vector2.Zero, Size).HasPoint(point) && !PointerPicker.IsCovered(this, GetGlobalTransform() * point);
    }

    // Põe um ponto do conteúdo no meio da área, ou o mais perto que der
    public void CenterOn(Vector2 point)
    {
        MoveContent(Size / 2f - point * _content.Scale);
    }

    // Refaz o zoom quando a janela muda de tamanho, porque ele depende da escala dela
    public void RefreshZoom()
    {
        ApplyZoom(GetZoom(), Size / 2f);
    }

    // Afasta ou volta ao normal, mantendo parado o ponto da área que está embaixo do mouse
    private void SetZoomedOut(bool zoomedOut, Vector2 anchor)
    {
        if (zoomedOut == _isZoomedOut) return;

        Release();
        _gliding?.Kill();
        _isZoomedOut = zoomedOut;
        _zoomButton.TextureNormal = zoomedOut ? ZoomInTexture : ZoomOutTexture;
        _zooming?.Kill();
        _zooming = CreateTween();
        _zooming.TweenMethod(Callable.From<float>(zoom => ApplyZoom(zoom, anchor)), _content.Scale.X, GetZoom(), ZoomDuration);
    }

    // Escala do conteúdo. Afastado, é mais ou menos a metade, acertada para cada pixel do desenho ocupar um número inteiro de pixels da tela
    private float GetZoom()
    {
        if (!_isZoomedOut) return 1f;

        float scale = GetGlobalTransform().Scale.X;
        return scale < 2f ? 0.5f : Mathf.Ceil(scale / 2f) / scale;
    }

    // Muda a escala do conteúdo sem tirar do lugar o ponto dele que está no anchor
    private void ApplyZoom(float zoom, Vector2 anchor)
    {
        Vector2 point = (anchor - _content.Position) / _content.Scale;
        _content.Scale = Vector2.One * zoom;
        MoveContent(anchor - point * zoom);
    }

    // Começa um clique, que pode virar um arrasto
    private void Grab(Vector2 mouse)
    {
        _gliding?.Kill();
        _isHeld = true;
        WasDragged = false;
        _grabMouse = mouse;
        _grabContent = _content.Position;

        // Sem isto, o clique passaria para o que está atrás do jogo quando o mouse sai da janela
        _clickThrough.KeepClickable = true;
    }

    // Leva o conteúdo junto com o mouse
    private void Follow(Vector2 mouse)
    {
        Vector2 distance = (mouse - _grabMouse) / GetGlobalTransform().Scale;
        WasDragged |= distance.Length() >= DragThreshold;
        if (!WasDragged) return;

        MouseDefaultCursorShape = CursorShape.Drag;
        MoveContent(_grabContent + distance);
    }

    // Solta o conteúdo
    private void Release()
    {
        if (!_isHeld) return;

        _isHeld = false;
        _clickThrough.KeepClickable = false;
        MouseDefaultCursorShape = CursorShape.Arrow;
    }

    // Área do conteúdo já com o zoom, contando do ponto 0, 0 dele
    private Rect2 ZoomedArea => new(ContentArea.Position * _content.Scale, ContentArea.Size * _content.Scale);

    // Move o conteúdo sem passar do fim dele, sempre em pixels inteiros
    private void MoveContent(Vector2 position)
    {
        Rect2 area = ZoomedArea;
        _content.Position = new Vector2(
            Limit(position.X, Size.X, area.Position.X, area.End.X),
            Limit(position.Y, Size.Y, area.Position.Y, area.End.Y)).Round();
        UpdateArrows();
    }

    // Prende a posição de um eixo entre o começo e o fim do conteúdo. Se ele cabe inteiro, fica no meio
    private static float Limit(float position, float size, float start, float end)
    {
        return end - start <= size ? (size - start - end) / 2f : Mathf.Clamp(position, size - end, -start);
    }

    // Mostra só as setas dos lados que ainda têm conteúdo escondido
    private void UpdateArrows()
    {
        Vector2 start = _content.Position + ZoomedArea.Position;
        Vector2 end = _content.Position + ZoomedArea.End - Size;
        foreach (var (arrow, side) in _arrows)
            arrow.Visible = side.X < 0f && start.X < -1f || side.X > 0f && end.X > 1f || side.Y < 0f && start.Y < -1f || side.Y > 0f && end.Y > 1f;
    }

    // Leva o conteúdo um pouco para o lado da seta. Com ela ainda apertada no fim, continua
    private void Glide(PixelButton arrow)
    {
        Vector2 from = _content.Position;
        Vector2 to = from - _arrows[arrow] * Size * ArrowStep;
        _gliding?.Kill();
        _gliding = CreateTween();
        _gliding.TweenMethod(Callable.From<Vector2>(MoveContent), from, to, ArrowDuration);
        _gliding.TweenCallback(Callable.From(() =>
        {
            if (arrow.ButtonPressed && arrow.IsVisibleInTree())
                Glide(arrow);
        }));
    }
}
