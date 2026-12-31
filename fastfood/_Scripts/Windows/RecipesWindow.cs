using Godot;
using System.Linq;

// Tela de Receitas: um cardápio aberto, com um item para cada combo, dos mais baratos para os mais caros. Os que faltam descobrir ficam escondidos
public partial class RecipesWindow : CenteredWindow
{
    private const string GroupName = "RecipesWindow";

    // Espera entre um cartão e o seguinte quando a tela abre, em segundos
    private const float CardDelay = 0.03f;

    /// <summary>Cena de cada cartão.</summary>
    [Export] public PackedScene CardScene { get; private set; }

    private RecipeManager _recipes;
    private Container _grid;

    // Procura a tela de Receitas na cena
    public static RecipesWindow Find(SceneTree tree)
    {
        return tree.GetFirstNodeInGroup(GroupName) as RecipesWindow;
    }

    // Cria os cartões e passa a acompanhar as descobertas
    public override void _Ready()
    {
        base._Ready();
        AddToGroup(GroupName);
        _recipes = GetNode<RecipeManager>("/root/RecipeManager");
        _grid = GetNode<Container>("Scroll/Grid");
        foreach (ComboData combo in GetNode<ContentCatalog>("/root/ContentCatalog").Combos)
        {
            var card = CardScene.Instantiate<RecipeCard>();
            _grid.AddChild(card);

            // Cada página tem duas colunas, com uma linha só entre elas
            card.Setup(_recipes, combo, card.GetIndex() % 2 == 0);
        }

        _recipes.Discovered += Refresh;
        Refresh();
    }

    // Deixa de acompanhar as descobertas ao sair da cena
    public override void _ExitTree()
    {
        base._ExitTree();
        _recipes.Discovered -= Refresh;
    }

    // Refaz os textos ao trocar o idioma
    public override void _Notification(int what)
    {
        base._Notification(what);
        if (what == NotificationTranslationChanged && IsNodeReady())
            Refresh();
    }

    // Abre com as comidas dos cartões aparecendo uma depois da outra
    public override void OpenFor(MainMenuWindow menu)
    {
        base.OpenFor(menu);
        foreach (RecipeCard card in _grid.GetChildren().OfType<RecipeCard>())
            card.PlayOpening(card.GetIndex() * CardDelay);
    }

    // Atualiza todos os cartões e a conta de cima
    private void Refresh()
    {
        RecipeCard[] cards = _grid.GetChildren().OfType<RecipeCard>().ToArray();
        foreach (RecipeCard card in cards)
            card.Refresh();

        GetNode<Label>("Header/Count").Text = $"{_recipes.Count} / {cards.Length}";
        GetNode<ProgressBar>("Header/Progress").Value = (float)_recipes.Count / cards.Length;
    }
}
