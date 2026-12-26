using Godot;

// Menu de estatísticas de uma barraca, que abre ao lado dela, ou por cima sem espaço: faturamento, média por segundo, comidas vendidas e clientes atendidos.
// Cada barraca tem o seu
public partial class StatsWindow : AttachedWindow
{
    // Espaço entre as linhas no painel, que é mais baixo
    private const int OverSeparation = 2;

    // A moldura combina com a da barraca
    protected override Texture2D SideTexture => _store.MenuFrame ?? base.SideTexture;

    private FoodStore _store;
    private StatsPanel _panel;
    private int _sideSeparation;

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
        _sideSeparation = _panel.GetThemeConstant("separation");
    }

    // Mantém os valores em dia. Fechada, a janela não processa
    public override void _Process(double delta)
    {
        base._Process(delta);
        _panel.Display(new[] { _store.Stats }, true);
    }

    // Abre com os valores do momento
    public void OpenBeside()
    {
        _panel.Display(new[] { _store.Stats }, false);
        AttachTo(_store);
    }

    // Aperta as linhas no painel
    protected override void OnPlaceChanged()
    {
        _panel.AddThemeConstantOverride("separation", IsOver ? OverSeparation : _sideSeparation);
    }
}
