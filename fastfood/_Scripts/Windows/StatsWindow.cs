using Godot;

// Janela de estatísticas colada em uma barraca: faturamento, média por segundo, comidas vendidas e clientes atendidos
public partial class StatsWindow : AttachedWindow
{
    private const string GroupName = "StatsWindow";

    private FoodStore _store;
    private Texture2D _defaultFrame;
    private StatsPanel _panel;

    // Procura a janela de estatísticas na cena
    public static StatsWindow Find(SceneTree tree)
    {
        return tree.GetFirstNodeInGroup(GroupName) as StatsWindow;
    }

    // Guarda o painel e a moldura padrão
    public override void _Ready()
    {
        base._Ready();
        AddToGroup(GroupName);
        _defaultFrame = Sprite.Texture;
        _panel = GetNode<StatsPanel>("Items");
    }

    // Mantém os valores em dia. Fechada, a janela não processa
    public override void _Process(double delta)
    {
        base._Process(delta);
        if (_store != null)
            _panel.Display(new[] { _store.Stats }, true);
    }

    // Abre colada na barraca. Fecha o Shop, porque só uma barraca fica com janela aberta por vez
    public void OpenFor(FoodStore store)
    {
        ShopWindow.Find(GetTree())?.Close();
        _store = store;
        Sprite.Texture = store.MenuFrame ?? _defaultFrame;
        _panel.Display(new[] { _store.Stats }, false);
        AttachTo(store);
    }
}
