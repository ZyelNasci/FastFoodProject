using Godot;
using System.Globalization;

// Janela de estatísticas colada em uma barraca: faturamento, média por segundo, comidas vendidas e clientes atendidos
public partial class StatsWindow : AttachedWindow
{
    private const string GroupName = "StatsWindow";

    private FoodStore _store;
    private Texture2D _defaultFrame;
    private Label _total;
    private Label _perSecond;
    private Label _foods;
    private Label _customers;

    // Procura a janela de estatísticas na cena
    public static StatsWindow Find(SceneTree tree)
    {
        return tree.GetFirstNodeInGroup(GroupName) as StatsWindow;
    }

    // Guarda os visores
    public override void _Ready()
    {
        base._Ready();
        AddToGroup(GroupName);
        _defaultFrame = Sprite.Texture;
        _total = GetNode<Label>("Items/Total/Label");
        _perSecond = GetNode<Label>("Items/PerSecond/Label");
        _foods = GetNode<Label>("Items/Foods/Label");
        _customers = GetNode<Label>("Items/Customers/Label");
    }

    // Mantém os valores em dia. Fechada, a janela não processa
    public override void _Process(double delta)
    {
        base._Process(delta);
        if (_store != null)
            UpdateValues(true);
    }

    // Abre colada na barraca. Fecha o Shop, porque só uma barraca fica com janela aberta por vez
    public void OpenFor(FoodStore store)
    {
        ShopWindow.Find(GetTree())?.Close();
        _store = store;
        Sprite.Texture = store.MenuFrame ?? _defaultFrame;
        UpdateValues(false);
        AttachTo(store);
    }

    // Escreve os valores. Com animate, os que só crescem dão um pulinho quando mudam
    private void UpdateValues(bool animate)
    {
        StoreStats stats = _store.Stats;
        SetValue(_total, MoneyManager.Format(stats.TotalEarned), animate);
        SetValue(_foods, stats.FoodsSold.ToString("N0", CultureInfo.InvariantCulture), animate);
        SetValue(_customers, stats.CustomersServed.ToString("N0", CultureInfo.InvariantCulture), animate);

        // A média muda o tempo todo, então não pula. As casas decimais aparecem porque ela começa baixa
        SetValue(_perSecond, "$ " + stats.GetPerSecond().ToString("N2", CultureInfo.InvariantCulture), false);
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
