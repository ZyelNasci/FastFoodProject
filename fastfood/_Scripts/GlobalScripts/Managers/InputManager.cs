using Godot;

// Autoload. Teclas que valem no jogo inteiro
public partial class InputManager : Node
{
    // Abre ou fecha o menu principal no Esc
    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed("ui_cancel"))
            MainMenuWindow.Find(GetTree())?.Toggle();
    }
}
