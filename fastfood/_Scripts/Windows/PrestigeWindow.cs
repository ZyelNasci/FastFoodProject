using Godot;

// Tela de prestígio: uma janela própria e grande, no meio da tela, com o universo de agora, a meta, o botão de ir para o próximo
// e a árvore de vantagens permanentes. Abre no lugar do menu principal, e o botão de voltar traz ele de volta
public partial class PrestigeWindow : PopupWindow
{
    private const string GroupName = "PrestigeWindow";

    // Abre sempre no meio e no maior tamanho que couber
    protected override bool RemembersPlace => false;

    // A janela é grande demais para o balão ficar ao lado dela
    public override bool HasInfoBesideItem => true;

    private PrestigeManager _prestige;
    private MoneyManager _money;
    private PerkTree _tree;
    private Control _summary;
    private Control _wallet;
    private Control _confirm;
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
        _tree = GetNode<PerkTree>("Tree");
        _summary = GetNode<Control>("Summary");
        _wallet = GetNode<Control>("Wallet");
        _confirm = GetNode<Control>("Confirm");
        _universe = GetNode<Label>("Summary/Universe");
        _goal = GetNode<Label>("Summary/Goal");
        _progress = GetNode<ProgressBar>("Summary/Progress");
        _stars = GetNode<Label>("Wallet/Stars");
        _travelButton = GetNode<Button>("Wallet/TravelButton");

        GetNode<PixelButton>("TopBar/BackButton").Pressed += GoBack;
        _travelButton.Pressed += () => AskTravel(true);
        GetNode<Button>("Confirm/GoButton").Pressed += () => PrestigePortal.Find(GetTree()).Begin();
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

    // Fecha o menu principal e abre no meio da tela
    public void OpenFor(MainMenuWindow menu)
    {
        menu.Close();
        UpdateTexts();
        AskTravel(false);
        FillScreen();
        Open();
        _tree.PlayOpening();
    }

    // Fecha e volta para o menu principal
    public void GoBack()
    {
        Close();
        MainMenuWindow.Find(GetTree()).Open();
    }

    // Vai para o meio da tela, no maior tamanho que couber nela
    private void FillScreen()
    {
        Vector2 screen = GetViewportRect().Size;
        int index = WindowSettings.Scales.Length - 1;
        while (index > 0 && !Fits(index, screen))
            index--;

        PlaceAt(index, (screen - GetSnapSize(index)) / 2f);
    }

    // Diz se a janela cabe na tela em um dos tamanhos da lista
    private bool Fits(int sizeIndex, Vector2 screen)
    {
        Vector2 size = GetSnapSize(sizeIndex) - Vector2.One * WindowSettings.SnapGap;
        return size.X <= screen.X && size.Y <= screen.Y;
    }

    // Espera o próximo quadro para refazer os textos
    private void OnPrestigeChanged()
    {
        _isDirty = true;
    }

    // Mostra a pergunta antes de zerar tudo, ou volta para a árvore
    private void AskTravel(bool ask)
    {
        _summary.Visible = !ask;
        _wallet.Visible = !ask;
        _tree.Visible = !ask;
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
