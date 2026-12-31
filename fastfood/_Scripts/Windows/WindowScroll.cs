using Godot;

// Lista com rolagem para usar dentro das janelas. Não recebe o mouse quando outra janela está na frente
public partial class WindowScroll : ScrollContainer
{
    /// <summary>Altura de cada fileira, em pixels. Com ela, a rolagem anda de fileira em fileira e nenhuma fica cortada. Em 0, a rolagem é livre.</summary>
    [Export] public int RowHeight { get; private set; }

    // Faz a barra parar só no começo de cada fileira
    public override void _Ready()
    {
        if (RowHeight > 0)
            GetVScrollBar().Step = RowHeight;
    }

    // Com fileiras, cada passo da roda do mouse anda uma
    public override void _GuiInput(InputEvent @event)
    {
        if (RowHeight <= 0 || @event is not InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.WheelUp or MouseButton.WheelDown } wheel) return;

        ScrollVertical += wheel.ButtonIndex == MouseButton.WheelUp ? -RowHeight : RowHeight;
        AcceptEvent();
    }

    // Diz se o ponto está na lista e não está coberto
    public override bool _HasPoint(Vector2 point)
    {
        return new Rect2(Vector2.Zero, Size).HasPoint(point) && !PointerPicker.IsCovered(this, GetGlobalTransform() * point);
    }
}
