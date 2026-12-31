using Godot;

// Base de tudo que pode ser arrastado com o mouse. Quem decide o que é pego é o DragManager
public partial class Draggable : Area2D
{
    [Signal] public delegate void DragStartedEventHandler();
    [Signal] public delegate void DragEndedEventHandler();

    // Quanto a velocidade do arrasto vira inclinação
    private const float LeanPerSpeed = 0.0005f;

    // Rapidez com que a inclinação acompanha o arrasto
    private const float LeanSharpness = 14f;

    public bool IsDragging { get; private set; }

    // Diz se o mouse está em cima
    protected bool IsHovered { get; private set; }

    // Deforma o desenho sem mudar o lugar nem a área de clique
    protected Juice Juice { get; private set; }

    // O que é deformado
    protected virtual CanvasItem JuiceTarget => Sprite;

    // Inclinação máxima durante o arrasto, em radianos
    protected virtual float MaxLean => 0.4f;

    protected internal Sprite2D Sprite { get; private set; }

    // Desenho do mouse quando está em cima
    public virtual Input.CursorShape CursorShape => Input.CursorShape.Arrow;

    // Metade do tamanho da imagem na tela, já com a escala
    public virtual Vector2 HalfSize => Sprite.Texture == null ? Vector2.Zero : Sprite.Texture.GetSize() * Sprite.GlobalScale.Abs() * 0.5f;

    private float _lastX;
    private float _dragSpeed;

    // Guarda a imagem do objeto
    public override void _Ready()
    {
        Sprite = GetNode<Sprite2D>("Sprite2D");
        Juice = Juice.Of(JuiceTarget);
    }

    // Inclina conforme a velocidade do arrasto
    public override void _Process(double delta)
    {
        if (!IsDragging && _dragSpeed == 0f) return;

        float speed = IsDragging && delta > 0 ? (GlobalPosition.X - _lastX) / (float)delta : 0f;
        _lastX = GlobalPosition.X;
        _dragSpeed = Mathf.Lerp(_dragSpeed, speed, 1f - Mathf.Exp(-LeanSharpness * (float)delta));
        if (Mathf.Abs(_dragSpeed) < 1f)
            _dragSpeed = 0f;

        Juice.HoldRotation(Mathf.Clamp(_dragSpeed * LeanPerSpeed, -MaxLean, MaxLean));
    }

    // Avisa que o mouse entrou ou saiu. Quem chama é o DragManager
    public virtual void SetHovered(bool hovered)
    {
        IsHovered = hovered;
    }

    // Começa o arrasto e põe o objeto na frente dos outros
    public virtual void StartDragging()
    {
        IsDragging = true;
        _lastX = GlobalPosition.X;
        MoveToFront();
        EmitSignal(SignalName.DragStarted);
    }

    // Termina o arrasto
    public virtual void StopDragging()
    {
        IsDragging = false;
        EmitSignal(SignalName.DragEnded);
    }

    // Move o objeto até a posição pedida, sem deixar ele sair da tela. Na mão, ele passa de um monitor para o outro
    public virtual void DragTo(Vector2 target)
    {
        Rect2 screen = IsDragging ? Screens.All : Screens.At(target);
        Vector2 min = screen.Position + HalfSize;
        Vector2 max = (screen.End - HalfSize).Max(min);

        GlobalPosition = target.Clamp(min, max);
    }
}
