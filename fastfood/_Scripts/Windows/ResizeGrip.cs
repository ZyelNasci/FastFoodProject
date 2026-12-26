using Godot;

// Beirada ou canto invisível de uma janela. Arrastar muda o tamanho dela. Quem cria e posiciona é a FloatingWindow
public partial class ResizeGrip : Draggable
{
    // Quanto a área passa para fora da janela, em pixels da tela
    private const float Outside = 4f;

    // Quanto a área entra na janela, em pixels da imagem. Os cantos entram mais, sem chegar nos botões da barra
    private const float Inside = 3f;
    private const float CornerInside = 5f;

    // Seta dupla na direção em que a beirada anda
    public override Input.CursorShape CursorShape => (_edges.X, _edges.Y) switch
    {
        (0, _) => Input.CursorShape.Vsize,
        (_, 0) => Input.CursorShape.Hsize,
        (1, 1) or (-1, -1) => Input.CursorShape.Fdiagsize,
        _ => Input.CursorShape.Bdiagsize
    };

    private readonly RectangleShape2D _shape = new();
    private CollisionShape2D _collision;
    private FloatingWindow _window;
    private Vector2I _edges;
    private Vector2 _start;

    // Diz de qual janela é e quais beiradas ela move: -1 = esquerda ou cima, 1 = direita ou baixo, 0 = nenhuma
    public void Setup(FloatingWindow window, Vector2I edges)
    {
        _window = window;
        _edges = edges;
        CollisionLayer = PhysicsLayers.Draggable;
        CollisionMask = 0;
        _collision = new CollisionShape2D { Shape = _shape };
        AddChild(_collision);
        AddChild(new Sprite2D { Name = "Sprite2D" });
    }

    // Fica no lugar certo em volta da parte visível da janela
    public void Place(Rect2 visible, float scale)
    {
        Rect2 outer = visible.Grow(Outside / scale);
        Rect2 inner = visible.Grow(-(_edges.X != 0 && _edges.Y != 0 ? CornerInside : Inside));
        Rect2 middle = visible.Grow(-CornerInside);
        (float left, float right) = GetSpan(_edges.X, outer.Position.X, inner.Position.X, middle.Position.X, middle.End.X, inner.End.X, outer.End.X);
        (float top, float bottom) = GetSpan(_edges.Y, outer.Position.Y, inner.Position.Y, middle.Position.Y, middle.End.Y, inner.End.Y, outer.End.Y);

        _shape.Size = new Vector2(right - left, bottom - top);
        _collision.Position = new Vector2(left + right, top + bottom) / 2f;
    }

    // Guarda de onde o arrasto começou
    public override void StartDragging()
    {
        base.StartDragging();
        _start = GlobalPosition;
        _window.StartStretching();
    }

    // Puxa a beirada o tanto que o mouse andou desde o começo. A janela é que leva esta área junto
    public override void DragTo(Vector2 target)
    {
        _window.Stretch(_edges, target - _start);
    }

    // Avisa a janela que acabou
    public override void StopDragging()
    {
        base.StopDragging();
        _window.StopStretching();
    }

    // Escolhe o trecho de uma direção: a ponta do começo, a do fim ou o meio
    private static (float, float) GetSpan(int edge, float outerStart, float innerStart, float middleStart, float middleEnd, float innerEnd, float outerEnd)
    {
        return edge switch
        {
            < 0 => (outerStart, innerStart),
            > 0 => (innerEnd, outerEnd),
            _ => (middleStart, middleEnd)
        };
    }
}
