using Godot;
using System.Linq;

// Autoload. Teclas que valem no jogo inteiro
public partial class InputManager : Node
{
    // Atalho de teste: dá dinheiro a cada barraca a cada aperto. Tirar antes de lançar o jogo
    private const Key TestMoneyKey = Key.F7;
    private const double TestMoneyAmount = 100000;

    // Trata o Esc, que abre ou fecha o menu principal, e o atalho de teste. No meio do prestígio, nada responde
    public override void _UnhandledInput(InputEvent @event)
    {
        if (GetNode<PrestigeManager>("/root/PrestigeManager").IsTraveling) return;

        if (@event.IsActionPressed("ui_cancel"))
            MainMenuWindow.Find(GetTree())?.Toggle();
        else if (@event is InputEventKey { Pressed: true, Echo: false, Keycode: TestMoneyKey })
        {
            foreach (FoodStore store in GetTree().GetNodesInGroup(FoodStore.GroupName).OfType<FoodStore>())
                store.AddMoney(TestMoneyAmount);
        }
    }
}
