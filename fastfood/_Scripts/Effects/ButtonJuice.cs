using Godot;

// Dá vida a um botão: reage ao mouse, amassa ao apertar, treme quando está desligado, e faz som
public static class ButtonJuice
{
    // Passa a reagir ao botão. Os que são só texto andam para o lado com o mouse em cima, e os outros crescem
    public static void Attach(BaseButton button, bool slides)
    {
        button.MouseDefaultCursorShape = Control.CursorShape.PointingHand;
        button.MouseEntered += () => OnEntered(button, slides);
        button.MouseExited += () => OnExited(button);
        button.ButtonDown += () => OnDown(button);
        button.ButtonUp += () => Juice.Of(button).Punch(0.08f);
        button.GuiInput += @event => OnInput(button, @event);
    }

    // Destaca o botão embaixo do mouse
    private static void OnEntered(BaseButton button, bool slides)
    {
        if (button.Disabled) return;

        SoundManager.Play(Sfx.Hover, volumeDb: -8f);
        if (slides)
            Juice.Of(button).HoldOffset(new Vector2(3f, 0f));
        else
            Juice.Of(button).HoldScale(Vector2.One * (button is TextureButton ? 1.18f : 1.05f));
    }

    // Volta ao normal quando o mouse sai
    private static void OnExited(BaseButton button)
    {
        Juice juice = Juice.Of(button);
        juice.HoldOffset(Vector2.Zero);
        juice.HoldScale(Vector2.One);
    }

    // Afunda o botão
    private static void OnDown(BaseButton button)
    {
        SoundManager.Play(Sfx.Press);
        Juice.Of(button).Punch(button is TextureButton ? -0.25f : -0.08f);
    }

    // Um clique num botão desligado treme e faz som de negado
    private static void OnInput(BaseButton button, InputEvent @event)
    {
        if (!button.Disabled || @event is not InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left }) return;

        SoundManager.Play(Sfx.Denied);
        Juice.Of(button).Shake(new Vector2(3f, 0f));
    }
}
