// Menu de estatísticas de uma barraca, que cai da barra dela como um dropdown: faturamento, média por segundo, comidas vendidas e clientes atendidos.
// Cada barraca tem o seu
public partial class StatsWindow : AttachedWindow
{
    private FoodStore _store;
    private StatsPanel _panel;

    // Diz de qual barraca é este menu. Chamado antes de entrar na cena
    public void Setup(FoodStore store)
    {
        _store = store;
    }

    // Guarda o painel
    public override void _Ready()
    {
        base._Ready();
        _panel = GetNode<StatsPanel>("Items");
    }

    // Mantém os valores em dia. Fechada, a janela não processa
    public override void _Process(double delta)
    {
        base._Process(delta);
        _panel.Display(new[] { _store.Stats }, true);
    }

    // Abre com os valores do momento
    public void OpenOver()
    {
        _panel.Display(new[] { _store.Stats }, false);
        AttachTo(_store);
    }
}
