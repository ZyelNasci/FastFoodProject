using Godot;
using System.Collections.Generic;
using System.Linq;

// Visores de estatísticas: faturamento, média por segundo, comidas vendidas e clientes atendidos.
// Soma as barracas que recebe, uma ou várias
public partial class StatsPanel : VBoxContainer
{
    private Label _total;
    private Label _perSecond;
    private Label _foods;
    private Label _customers;

    // Guarda os visores
    public override void _Ready()
    {
        _total = GetNode<Label>("Total/Label");
        _perSecond = GetNode<Label>("PerSecond/Label");
        _foods = GetNode<Label>("Foods/Label");
        _customers = GetNode<Label>("Customers/Label");
    }

    // Escreve os valores. Com animate, os que só crescem dão um pulinho quando mudam
    public void Display(IReadOnlyCollection<StoreStats> stats, bool animate)
    {
        SetValue(_total, MoneyManager.Format(stats.Sum(store => store.TotalEarned)), animate);
        SetValue(_foods, LanguageManager.FormatNumber(stats.Sum(store => store.FoodsSold)), animate);
        SetValue(_customers, LanguageManager.FormatNumber(stats.Sum(store => store.CustomersServed)), animate);

        // A média muda o tempo todo, então não pula. As casas decimais aparecem porque ela começa baixa
        SetValue(_perSecond, "$ " + LanguageManager.FormatNumber(stats.Sum(store => store.GetPerSecond()), 2), false);
    }

    // Escreve num visor, se o texto for outro
    private static void SetValue(Label label, string text, bool animate)
    {
        if (label.Text == text) return;

        label.Text = text;
        if (!animate) return;

        Juice juice = Juice.Of(label);
        juice.Pivot = new Vector2(0f, label.Size.Y / 2f);
        juice.Punch(0.1f);
    }
}
