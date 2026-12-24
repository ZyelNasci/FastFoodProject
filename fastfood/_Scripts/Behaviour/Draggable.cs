using Godot;

// Base de tudo que pode ser arrastado com o mouse. Quem decide o que é pego é o DragManager
public partial class Draggable : Area2D
{
    [Signal] public delegate void DragStartedEventHandler();
    [Signal] public delegate void DragEndedEventHandler();

    public bool IsDragging { get; private set; }

    protected internal Sprite2D Sprite { get; private set; }

    // Metade do tamanho da imagem na tela, já com a escala
    public virtual Vector2 HalfSize => Sprite.Texture == null ? Vector2.Zero : Sprite.Texture.GetSize() * Sprite.GlobalScale.Abs() * 0.5f;

    // Guarda a imagem do objeto
    public override void _Ready()
    {
        Sprite = GetNode<Sprite2D>("Sprite2D");
    }

    // Começa o arrasto e põe o objeto na frente dos outros
    public virtual void StartDragging()
    {
        IsDragging = true;
        MoveToFront();
        EmitSignal(SignalName.DragStarted);
    }

    // Termina o arrasto
    public virtual void StopDragging()
    {
        IsDragging = false;
        EmitSignal(SignalName.DragEnded);
    }

    // Move o objeto até a posição pedida, sem deixar ele sair da tela
    public virtual void DragTo(Vector2 target)
    {
        Vector2 screenSize = GetViewportRect().Size;
        Vector2 min = HalfSize;
        Vector2 max = (screenSize - HalfSize).Max(min);

        GlobalPosition = target.Clamp(min, max);
    }
}
