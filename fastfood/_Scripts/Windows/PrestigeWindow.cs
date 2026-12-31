using Godot;

// Tela de prestígio: o quadro da viagem, com o planeta de agora, o próximo e o botão de ir para ele, e a árvore de vantagens permanentes
public partial class PrestigeWindow : CenteredWindow
{
    private const string GroupName = "PrestigeWindow";

    private PrestigeManager _prestige;
    private MoneyManager _money;
    private PanView _sky;
    private PerkTree _tree;
    private PrestigeJourney _journey;
    private Label _stars;
    private Control _confirm;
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
        _sky = GetNode<PanView>("Sky");
        _tree = GetNode<PerkTree>("Sky/Tree");
        Resized += _sky.RefreshZoom;
        _journey = GetNode<PrestigeJourney>("Journey");
        _stars = GetNode<Label>("Stars");
        _confirm = GetNode<Control>("Confirm");

        _journey.TravelButton.Pressed += () => AskTravel(true);
        GetNode<Button>("Confirm/GoButton").Pressed += () => PrestigePortal.Find(GetTree()).Begin();
        GetNode<Button>("Confirm/CancelButton").Pressed += () => AskTravel(false);
        InfoBalloon.Attach(_journey.TravelButton, GetTravelInfo);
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
        _tree.Refresh();
        UpdateTexts();
    }

    // Refaz os textos ao trocar o idioma
    public override void _Notification(int what)
    {
        base._Notification(what);
        if (what == NotificationTranslationChanged && IsNodeReady())
            UpdateTexts();
    }

    // Abre sempre na árvore, sem a pergunta
    public override void OpenFor(MainMenuWindow menu)
    {
        UpdateTexts();
        AskTravel(false);
        base.OpenFor(menu);
        _tree.PlayOpening();
    }

    // Espera o próximo quadro para refazer os textos
    private void OnPrestigeChanged()
    {
        _isDirty = true;
    }

    // Mostra a pergunta antes de zerar tudo, ou volta para a árvore. Os planetas continuam à mostra
    private void AskTravel(bool ask)
    {
        _journey.ShowButton(!ask);
        _stars.Visible = !ask;
        _sky.Visible = !ask;
        _confirm.Visible = ask;
    }

    // Escreve a viagem, as estrelas e o que o prestígio dá
    private void UpdateTexts()
    {
        _journey.Refresh();
        _stars.Text = LanguageManager.Translate("Your stars: {0}", PrestigeManager.FormatStars(_prestige.Stars));
        if (_prestige.Next != null)
            GetNode<Label>("Confirm/Reward").Text = GetReward();
    }

    // Explica o prestígio no balão do botão
    private InfoText GetTravelInfo()
    {
        return new InfoText(
            LanguageManager.Translate("Prestige"),
            LanguageManager.Translate("Your stores move to another universe, with new customers, and start from zero. Every prestige gives stars, and all of them together unlock the whole tree."),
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
