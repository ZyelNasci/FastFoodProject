using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

// Autoload. Guarda as receitas, que são os combos que o jogador já descobriu. Elas não zeram num prestígio
public partial class RecipeManager : Node
{
    // Seção do save que continua depois de um prestígio
    public const string Section = "recipes";

    private const string DiscoveredKey = "discovered";
    private const string BannerPath = "res://_Prefabs/EventBanner.tscn";

    // Onde um save antigo guardava os combos já montados
    private const string OldKey = "known_combos";

    // Avisa que uma receita foi descoberta
    public event Action Discovered;

    public int Count => _discovered.Count;

    private readonly HashSet<string> _discovered = new();
    private SaveManager _save;

    // Lê o save e passa a participar dele
    public override void _Ready()
    {
        _save = GetNode<SaveManager>("/root/SaveManager");
        Variant old = _save.Data.GetValue(AchievementManager.Section, OldKey, System.Array.Empty<string>());
        IEnumerable<string> ids = GetNode<ContentCatalog>("/root/ContentCatalog").Combos.Select(combo => combo.Id);
        _discovered.UnionWith(_save.Data.GetValue(Section, DiscoveredKey, old).AsStringArray().Intersect(ids));
        _save.Saving += data => data.SetValue(Section, DiscoveredKey, _discovered.ToArray());
        _save.ProgressReset += _discovered.Clear;
    }

    // Diz se o combo já foi descoberto
    public bool IsDiscovered(ComboData combo)
    {
        return _discovered.Contains(combo.Id);
    }

    // Descobre um combo que acabou de ser montado e mostra o aviso no alto da tela. Repetido, não faz nada.
    // Quieto, não mostra o aviso, como num save que já tinha o combo montado
    public void Discover(ComboData combo, bool isQuiet = false)
    {
        if (!_discovered.Add(combo.Id)) return;

        _save.RequestSave();
        if (!isQuiet)
            Announce(combo);

        Discovered?.Invoke();
    }

    // Mostra o nome da receita, as comidas e quanto ela rende
    private void Announce(ComboData combo)
    {
        var banner = GD.Load<PackedScene>(BannerPath).Instantiate<EventBanner>();
        GetTree().CurrentScene.AddChild(banner);
        banner.Play(LanguageManager.Translate("New recipe: {0}", LanguageManager.Translate(combo.DisplayName)),
            combo.ListFoods(), LanguageManager.Translate("Sales +{0}%", combo.BonusPercent));
    }

    // Uma linha para cada receita descoberta que leva a comida, e quantas faltam descobrir. Sem nenhuma receita, fica vazio
    public string DescribeRecipesWith(FoodData food)
    {
        List<ComboData> combos = GetNode<ContentCatalog>("/root/ContentCatalog").Combos.Where(combo => combo.Foods.Contains(food)).ToList();
        string lines = string.Concat(combos.Where(IsDiscovered).Select(combo => "\n" + combo.Describe()));
        int hidden = combos.Count(combo => !IsDiscovered(combo));
        return hidden == 0 ? lines : lines + "\n" + LanguageManager.Translate("Recipes to discover: {0}", hidden);
    }
}
