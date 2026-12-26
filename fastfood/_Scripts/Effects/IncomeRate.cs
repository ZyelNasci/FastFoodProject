using Godot;
using System.Linq;

// Texto com quanto entra de Royalties por segundo: a parte deles no que todas as barracas juntas fazem, na média do último minuto
public partial class IncomeRate : Label
{
    // Mantém o valor em dia. Com a janela fechada, não processa
    public override void _Process(double delta)
    {
        double rate = GetNode<MoneyManager>("/root/MoneyManager").RoyaltyRate * GetTree().GetNodesInGroup(FoodStore.GroupName).OfType<FoodStore>().Sum(store => store.Stats.GetPerSecond());
        Text = LanguageManager.Translate("{0} per second", MoneyManager.FormatRoyaltyRate(rate));
    }
}
