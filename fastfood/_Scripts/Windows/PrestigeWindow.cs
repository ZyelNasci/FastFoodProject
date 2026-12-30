using Godot;
using System.Collections.Generic;
using System.Linq;

// Tela de prestígio, no lugar do menu principal: o universo de agora, a meta, o botão de ir para o próximo e as vantagens permanentes
public partial class PrestigeWindow : OfferWindow
{
    private const string GroupName = "PrestigeWindow";

    private PrestigeManager _prestige;
    private MoneyManager _money;
    private Control _summary;
    private Control _confirm;
    private Control _scroll;
    private Label _universe;
    private Label _goal;
    private ProgressBar _progress;
    private Label _stars;
    private Button _travelButton;
    private bool _isDirty;

    // Procura a tela de prestígio na cena
    public static PrestigeWindow Find(SceneTree tree)
    {
        return tree.GetFirstNodeInGroup(GroupName) as PrestigeWindow;
    }

    // Liga os botões e passa a acompanhar o prestígio
    public override void _Ready()
    {
        base._Ready();
        AddToGroup(GroupName);
        _prestige = GetNode<PrestigeManager>("/root/PrestigeManager");
        _money = GetNode<MoneyManager>("/root/MoneyManager");
        _summary = GetNode<Control>("Summary");
        _confirm = GetNode<Control>("Confirm");
        _scroll = GetNode<Control>("Scroll");
        _universe = GetNode<Label>("Summary/Universe");
        _goal = GetNode<Label>("Summary/Goal");
        _progress = GetNode<ProgressBar>("Summary/Progress");
        _stars = GetNode<Label>("Summary/Stars");
        _travelButton = GetNode<Button>("Summary/TravelButton");

        _travelButton.Pressed += () => AskTravel(true);
        GetNode<Button>("Confirm/GoButton").Pressed += _prestige.TryPrestige;
        GetNode<Button>("Confirm/CancelButton").Pressed += () => AskTravel(false);
        InfoBalloon.Attach(_travelButton, GetTravelInfo);
        _prestige.Changed += OnPrestigeChanged;
    }

    // Deixa de acompanhar o prestígio ao sair da cena
    public override void _ExitTree()
    {
        base._ExitTree();
        _prestige.Changed -= OnPrestigeChanged;
    }

    // Refaz os textos no máximo uma vez por quadro, porque os Royalties entram o tempo todo. Fechada, a tela não processa
    public override void _Process(double delta)
    {
        base._Process(delta);
        if (!_isDirty) return;

        _isDirty = false;
        RefreshItems();
        UpdateTexts();
    }

    // Refaz os textos ao trocar o idioma
    public override void _Notification(int what)
    {
        base._Notification(what);
        if (what == NotificationTranslationChanged && IsNodeReady())
            UpdateTexts();
    }

    // Abre no lugar do menu principal
    public void OpenFor(MainMenuWindow menu)
    {
        ShowTabs(Tabs);
        UpdateTexts();
        AskTravel(false);
        AttachTo(menu);
    }

    // Uma oferta por vantagem permanente
    protected override IEnumerable<ShopOffer> GetOffers(ShopTab tab)
    {
        return Catalog.Perks.Select(perk => new PerkOffer(_prestige, perk));
    }

    // Espera o próximo quadro para refazer os textos
    private void OnPrestigeChanged()
    {
        _isDirty = true;
    }

    // Mostra a pergunta antes de zerar tudo, ou volta para a tela normal
    private void AskTravel(bool ask)
    {
        _summary.Visible = !ask;
        _scroll.Visible = !ask;
        _confirm.Visible = ask;
    }

    // Escreve o universo, a meta e o que o prestígio dá
    private void UpdateTexts()
    {
        UniverseData next = _prestige.Next;
        _universe.Text = LanguageManager.Translate("Universe: {0}", LanguageManager.Translate(_prestige.Current.DisplayName));
        _stars.Text = LanguageManager.Translate("Your stars: {0}", PrestigeManager.FormatStars(_prestige.Stars));
        _goal.Text = next == null
            ? LanguageManager.Translate("Last one, for now")
            : $"{MoneyManager.FormatShortRoyalties(_prestige.Earned)} / {MoneyManager.FormatShortRoyalties(_prestige.Goal)}";
        _progress.Visible = next != null;
        _progress.Value = _prestige.Earned / _prestige.Goal;

        _travelButton.Visible = next != null;
        _travelButton.Disabled = !_prestige.CanPrestige;
        _travelButton.Text = LanguageManager.Translate("Prestige {0}", "+" + PrestigeManager.FormatStars(_prestige.StarReward));
        if (next != null)
            GetNode<Label>("Confirm/Reward").Text = GetReward();
    }

    // Explica o prestígio no balão do botão
    private InfoText GetTravelInfo()
    {
        return new InfoText(
            LanguageManager.Translate("Prestige"),
            LanguageManager.Translate("Your stores move to another universe, with new customers, and start from zero. Earn more Royalties than the goal to receive more stars."),
            GetReward());
    }

    // O que o jogador ganha com o próximo prestígio
    private string GetReward()
    {
        int rate = Mathf.RoundToInt(_money.RoyaltyRate * 100.0);
        int nextRate = Mathf.RoundToInt((_money.RoyaltyRate + _prestige.NextRoyaltyBonus) * 100.0);
        return LanguageManager.Translate("Royalties: {0}% > {1}%", rate, nextRate) + "\n" + LanguageManager.Translate("Stars: {0}", "+" + _prestige.StarReward);
    }
}
