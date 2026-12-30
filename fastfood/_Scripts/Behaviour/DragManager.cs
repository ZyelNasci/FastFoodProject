using Godot;

// Pega, move e solta os objetos arrastáveis com o mouse
public partial class DragManager : Node2D
{
    private Draggable _selected;
    private Draggable _hovered;
    private Vector2 _grabOffset;
    private ClickThroughManager _clickThrough;

    // Busca quem controla o clique que atravessa a janela
    public override void _Ready()
    {
        _clickThrough = GetNode<ClickThroughManager>("/root/ClickThroughManager");
    }

    // Descobre o que está embaixo do mouse, para destacar
    public override void _PhysicsProcess(double delta)
    {
        if (_selected != null) return;

        SetHovered(_clickThrough.IsMouseOver ? PointerPicker.FindTop(this, _clickThrough.MousePosition) as Draggable : null);
    }

    // Durante um arrasto, trata o movimento e o soltar antes da interface, para um botão no caminho não interromper
    public override void _Input(InputEvent @event)
    {
        if (_selected == null) return;

        // A comida pode ter sido trocada por outra enquanto estava na mão
        if (!IsInstanceValid(_selected))
        {
            Release();
            return;
        }

        if (@event is InputEventMouseMotion motion)
            _selected.DragTo(ToWorld(motion.Position) - _grabOffset);
        else if (@event is InputEventMouseButton && @event.IsActionReleased("game_action"))
            Release();
        else
            return;

        GetViewport().SetInputAsHandled();
    }

    // Pega um objeto quando o clique não foi usado pela interface
    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton button && button.IsActionPressed("game_action"))
            TryGrab(ToWorld(button.Position));
    }

    // Solta o objeto se a janela perder o foco, para ele não ficar preso ao mouse
    public override void _Notification(int what)
    {
        // O aviso passa por todos os nós de uma vez, e durante ele nenhum pode trocar de pai. Por isso, solta logo depois
        if (what == NotificationApplicationFocusOut)
            Callable.From(Release).CallDeferred();
    }

    // Converte uma posição da tela para o mundo do jogo
    private Vector2 ToWorld(Vector2 screenPosition)
    {
        return GetCanvasTransform().AffineInverse() * screenPosition;
    }

    // Pega o objeto que está na frente, embaixo do mouse. Se na frente houver algo que não é arrastado, não pega nada
    private void TryGrab(Vector2 position)
    {
        Release();
        if (GetNode<PrestigeManager>("/root/PrestigeManager").IsTraveling) return;

        if (PointerPicker.FindTop(this, position) is not Draggable target) return;

        SetHovered(target);
        _selected = target;
        _grabOffset = position - target.GlobalPosition;
        _clickThrough.KeepClickable = true;
        target.StartDragging();
    }

    // Troca o objeto destacado e o desenho do mouse
    private void SetHovered(Draggable target)
    {
        if (_hovered == target) return;

        if (IsInstanceValid(_hovered))
            _hovered.SetHovered(false);

        _hovered = target;
        _hovered?.SetHovered(true);
        Input.SetDefaultCursorShape(target?.CursorShape ?? Input.CursorShape.Arrow);
    }

    // Solta o objeto que está sendo arrastado
    private void Release()
    {
        if (_selected == null) return;

        Draggable released = _selected;
        _selected = null;
        _clickThrough.KeepClickable = false;
        if (IsInstanceValid(released))
            released.StopDragging();
    }
}
