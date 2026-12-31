using Godot;
using System.Linq;

// Tela de conquistas: uma estante de troféus, com um nicho para cada uma. Em cima ficam quantas já foram desbloqueadas e uma barra
public partial class AchievementsWindow : CenteredWindow
{
    private const string GroupName = "AchievementsWindow";

    // Espera entre uma coluna e a seguinte, e entre uma fileira e a de baixo, quando os troféus aparecem, em segundos
    private const float ColumnDelay = 0.02f;
    private const float RowDelay = 0.05f;

    /// <summary>Cena de cada nicho.</summary>
    [Export] public PackedScene SlotScene { get; private set; }

    private AchievementManager _achievements;
    private GridContainer _grid;

    // Procura a tela de conquistas na cena
    public static AchievementsWindow Find(SceneTree tree)
    {
        return tree.GetFirstNodeInGroup(GroupName) as AchievementsWindow;
    }

    // Cria os nichos e passa a acompanhar as conquistas
    public override void _Ready()
    {
        base._Ready();
        AddToGroup(GroupName);
        _achievements = GetNode<AchievementManager>("/root/AchievementManager");
        _grid = GetNode<GridContainer>("Scroll/Grid");
        foreach (AchievementData achievement in GetNode<ContentCatalog>("/root/ContentCatalog").Achievements)
        {
            var slot = SlotScene.Instantiate<AchievementSlot>();
            _grid.AddChild(slot);
            slot.Setup(_achievements, achievement);
        }

        _achievements.Unlocked += Refresh;
        Refresh();
    }

    // Deixa de acompanhar as conquistas ao sair da cena
    public override void _ExitTree()
    {
        base._ExitTree();
        _achievements.Unlocked -= Refresh;
    }

    // Abre com os troféus aparecendo em onda, a partir do canto de cima
    public override void OpenFor(MainMenuWindow menu)
    {
        Refresh();
        base.OpenFor(menu);
        foreach (AchievementSlot slot in _grid.GetChildren().OfType<AchievementSlot>())
            slot.PlayOpening(slot.GetIndex() % _grid.Columns * ColumnDelay + slot.GetIndex() / _grid.Columns * RowDelay);
    }

    // Atualiza todos os nichos e a conta de cima
    private void Refresh()
    {
        AchievementSlot[] slots = _grid.GetChildren().OfType<AchievementSlot>().ToArray();
        foreach (AchievementSlot slot in slots)
            slot.Refresh();

        int unlocked = slots.Count(slot => slot.IsUnlocked);
        GetNode<Label>("Header/Count").Text = $"{unlocked} / {slots.Length}";
        GetNode<ProgressBar>("Header/Progress").Value = (float)unlocked / slots.Length;
    }
}
