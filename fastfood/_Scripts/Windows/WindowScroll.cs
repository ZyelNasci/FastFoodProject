using Godot;

// Lista com rolagem para usar dentro das janelas. Não recebe o mouse quando outra janela está na frente
public partial class WindowScroll : ScrollContainer
{
    // Diz se o ponto está na lista e não está coberto
    public override bool _HasPoint(Vector2 point)
    {
        return new Rect2(Vector2.Zero, Size).HasPoint(point) && !PointerPicker.IsCovered(this, GetGlobalTransform() * point);
    }
}
