using Godot;
using System.Collections.Generic;
using System.Linq;

// Tela de estatísticas gerais, no lugar do menu principal: a soma de todas as barracas
public partial class GeneralStatsWindow : AttachedWindow
{
    private const string GroupName = "GeneralStatsWindow";

    private StatsPanel _panel;

    // Procura a tela de estatísticas gerais na cena
    public static GeneralStatsWindow Find(SceneTree tree)
    {
        return tree.GetFirstNodeInGroup(GroupName) as GeneralStatsWindow;
    }

    // Guarda o painel
    public override void _Ready()
    {
        base._Ready();
        AddToGroup(GroupName);
        _panel = GetNode<StatsPanel>("Items");
    }

    // Mantém os valores em dia. Fechada, a tela não processa
    public override void _Process(double delta)
    {
        base._Process(delta);
        _panel.Display(GetStats(), true);
    }

    // Abre no lugar do menu principal
    public void OpenFor(MainMenuWindow menu)
    {
        _panel.Display(GetStats(), false);
        AttachTo(menu);
    }

    // Estatísticas de todas as barracas do jogador
    private List<StoreStats> GetStats()
    {
        return GetTree().GetNodesInGroup(FoodStore.GroupName).OfType<FoodStore>().Select(store => store.Stats).ToList();
    }
}
