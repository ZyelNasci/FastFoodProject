using Godot;
using System.Linq;

// Um item do cardápio da tela de Receitas. Descoberto, mostra o nome, as 3 comidas, a descrição e quanto o combo rende.
// Os que faltam são uma cloche fechada, sem nenhuma pista das comidas
public partial class RecipeCard : Control
{
    // Espaço entre o pontilhado e os textos dos lados dele, em pixels
    private const float LeaderGap = 4f;

    private RecipeManager _recipes;
    private ComboData _combo;

    // Recebe o combo que ele mostra e se tem a linha que o separa do item da direita
    public void Setup(RecipeManager recipes, ComboData combo, bool hasDivider)
    {
        GetNode<Control>("Divider").Visible = hasDivider;
        _recipes = recipes;
        _combo = combo;
        for (int i = 0; i < combo.Foods.Length; i++)
            GetFood(i).Texture = combo.Foods[i].Texture;

        InfoBalloon.Attach(this, GetInfo);
    }

    // Mostra a receita, ou só a cloche fechada
    public void Refresh()
    {
        bool isKnown = _recipes.IsDiscovered(_combo);
        foreach (Control part in new[] { "Name", "Leader", "Bonus", "Foods", "Details" }.Select(name => GetNode<Control>(name)))
            part.Visible = isKnown;

        GetNode<Control>("Cloche").Visible = !isKnown;
        if (!isKnown) return;

        GetNode<Label>("Name").Text = LanguageManager.Translate(_combo.DisplayName);
        GetNode<Label>("Bonus").Text = $"+{_combo.BonusPercent}%";
        GetNode<Label>("Details").Text = LanguageManager.Translate(_combo.Details);
        PlaceLeader();
    }

    // Liga o nome ao bônus com um pontilhado, como o preço de um cardápio
    private void PlaceLeader()
    {
        var title = GetNode<Label>("Name");
        var bonus = GetNode<Label>("Bonus");
        var leader = GetNode<Control>("Leader");
        float start = title.Position.X + title.GetMinimumSize().X + LeaderGap;
        float end = bonus.Position.X + bonus.Size.X - bonus.GetMinimumSize().X - LeaderGap;
        leader.Position = new Vector2(start, leader.Position.Y);
        leader.Size = new Vector2(Mathf.Max(end - start, 0f), leader.Size.Y);
    }

    // Faz as comidas, ou a cloche, aparecerem depois de uma espera, em segundos
    public void PlayOpening(float delay)
    {
        Juice.Of(GetNode<Control>("Cloche")).PopIn(delay);
        for (int i = 0; i < _combo.Foods.Length; i++)
            Juice.Of(GetFood(i)).PopIn(delay + i * 0.04f);
    }

    // Diz os nomes das comidas e o que o combo dá, ou como descobrir
    private InfoText GetInfo()
    {
        return _recipes.IsDiscovered(_combo)
            ? new InfoText(LanguageManager.Translate(_combo.DisplayName), _combo.ListFoods(), LanguageManager.Translate("Sales +{0}%", _combo.BonusPercent))
            : new InfoText(LanguageManager.Translate("Undiscovered recipe"), LanguageManager.Translate("Try different foods together in a store to discover it."), "");
    }

    // Imagem de uma das comidas
    private TextureRect GetFood(int index)
    {
        return GetNode<TextureRect>($"Foods/Food{index + 1}");
    }
}
