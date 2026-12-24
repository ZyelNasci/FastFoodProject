using Godot;

// Botão de texto das janelas. Não recebe o clique quando outra janela está na frente
public partial class TextButton : Button
{
    // Diz se o ponto está no botão e não está coberto
    public override bool _HasPoint(Vector2 point)
    {
        return new Rect2(Vector2.Zero, Size).HasPoint(point) && !PointerPicker.IsCovered(this, GetGlobalTransform() * point);
    }
}
