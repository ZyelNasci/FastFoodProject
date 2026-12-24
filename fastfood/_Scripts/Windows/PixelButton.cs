using Godot;

// Botão de imagem que clareia com o mouse em cima, escurece ao apertar e apaga quando desligado
public partial class PixelButton : TextureButton
{
    private static readonly Color NormalColor = new(0.92f, 0.92f, 0.92f);
    private static readonly Color HoverColor = Colors.White;
    private static readonly Color PressedColor = new(0.7f, 0.7f, 0.7f);
    private static readonly Color DisabledColor = new(1f, 1f, 1f, 0.4f);

    // Passa a trocar a cor junto com o estado do botão
    public override void _Ready()
    {
        MouseEntered += UpdateColor;
        MouseExited += UpdateColor;
        ButtonDown += UpdateColor;
        ButtonUp += UpdateColor;
        ButtonJuice.Attach(this, false);
        UpdateColor();
    }

    // Diz se o ponto está no controle e não está coberto por outra janela
    public override bool _HasPoint(Vector2 point)
    {
        return new Rect2(Vector2.Zero, Size).HasPoint(point) && !PointerPicker.IsCovered(this, GetGlobalTransform() * point);
    }

    // Liga ou desliga o botão
    public void SetEnabled(bool enabled)
    {
        Disabled = !enabled;
        UpdateColor();
    }

    // Aplica a cor do estado atual
    private void UpdateColor()
    {
        SelfModulate = GetDrawMode() switch
        {
            DrawMode.Disabled => DisabledColor,
            DrawMode.Pressed or DrawMode.HoverPressed => PressedColor,
            DrawMode.Hover => HoverColor,
            _ => NormalColor
        };
    }
}
