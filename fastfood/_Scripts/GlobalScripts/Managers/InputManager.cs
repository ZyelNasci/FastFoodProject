using Godot;
using System.Linq;

// Autoload. Teclas que valem no jogo inteiro
public partial class InputManager : Node
{
    // Atalho de teste: dá dinheiro a cada barraca a cada aperto. Tirar antes de lançar o jogo
    private const Key TestMoneyKey = Key.F7;
    private const double TestMoneyAmount = 100000;

    // Atalho de teste: completa a meta e vai para o próximo universo. Tirar antes de lançar o jogo
    private const Key TestPrestigeKey = Key.F9;

    // Trata o Esc, que abre ou fecha o menu principal, e os atalhos de teste. No meio do prestígio, nada responde
    public override void _UnhandledInput(InputEvent @event)
    {
        var prestige = GetNode<PrestigeManager>("/root/PrestigeManager");
        if (prestige.IsTraveling) return;

        if (@event.IsActionPressed("ui_cancel"))
            MainMenuWindow.Find(GetTree())?.Toggle();
        else if (@event is InputEventKey { Pressed: true, Echo: false, Keycode: TestMoneyKey })
        {
            foreach (FoodStore store in GetTree().GetNodesInGroup(FoodStore.GroupName).OfType<FoodStore>())
                store.AddMoney(TestMoneyAmount);
        }
        else if (@event is InputEventKey { Pressed: true, Echo: false, Keycode: TestPrestigeKey })
            SkipToNextUniverse(prestige);
    }

    // Completa o que falta da meta e abre o portal. No último universo, não faz nada
    private void SkipToNextUniverse(PrestigeManager prestige)
    {
        if (prestige.Next == null || PrestigePortal.Find(GetTree()) is not { } portal) return;

        if (!prestige.CanPrestige)
            prestige.AddEarned(prestige.Goal - prestige.Earned);

        portal.Begin();
    }
}
