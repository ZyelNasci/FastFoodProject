using Godot;

// Janela do menu principal: Royalties, ganho por segundo, compra de barraca, fechar o jogo e as telas de upgrades, de comidas, de receitas, de prestígio, de conquistas, de estatísticas, de settings e de eventos,
// que aparecem no lugar dela
public partial class MainMenuWindow : PopupWindow
{
    private const string GroupName = "MainMenuWindow";

    // Estica pelas beiradas
    public override bool CanStretch => true;

    // Encaixa nas barracas e entra nos grupos
    public override bool CanGroup => true;

    private MoneyManager _money;
    private StoreManager _stores;
    private Button _newStoreButton;

    // Procura o menu principal na cena
    public static MainMenuWindow Find(SceneTree tree)
    {
        return tree.GetFirstNodeInGroup(GroupName) as MainMenuWindow;
    }

    // Liga os botões
    public override void _Ready()
    {
        base._Ready();
        AddToGroup(GroupName);
        _money = GetNode<MoneyManager>("/root/MoneyManager");
        _stores = GetNode<StoreManager>("../StoreManager");
        _newStoreButton = GetNode<Button>("Items/NewStoreButton");

        _newStoreButton.Pressed += _stores.TryBuyStore;
        InfoBalloon.Attach(_newStoreButton, () => new InfoText(
            LanguageManager.Translate("New store"),
            LanguageManager.Translate("It has its own money and starts from zero. You pay with Royalties ◆, the blue money of this menu.")));
        InfoBalloon.Attach(GetNode<Control>("Items/Money"), () => new InfoText(
            LanguageManager.Translate("Royalties"),
            LanguageManager.Translate("You receive {0}% of everything your stores earn, and they lose nothing. Use it to open new stores.", Mathf.RoundToInt(_money.RoyaltyRate * 100.0))));
        GetNode<Button>("Items/UpgradesButton").Pressed += () => BulkShopWindow.Find(GetTree()).OpenFor(this, ShopSection.Upgrades);
        GetNode<Button>("Items/FoodsButton").Pressed += () => BulkShopWindow.Find(GetTree()).OpenFor(this, ShopSection.Foods);
        GetNode<Button>("Items/RecipesButton").Pressed += () => RecipesWindow.Find(GetTree()).OpenFor(this);
        GetNode<Button>("Items/PrestigeButton").Pressed += () => PrestigeWindow.Find(GetTree()).OpenFor(this);
        GetNode<Button>("Items/AchievementsButton").Pressed += () => AchievementsWindow.Find(GetTree()).OpenFor(this);
        GetNode<Button>("Items/StatisticsButton").Pressed += () => GeneralStatsWindow.Find(GetTree()).OpenFor(this);
        GetNode<Button>("Items/SettingsButton").Pressed += () => SettingsWindow.Find(GetTree()).OpenFor(this);
        GetNode<Button>("Items/EventsButton").Pressed += () => EventsWindow.Find(GetTree()).OpenFor(this);
        GetNode<Button>("Items/QuitButton").Pressed += SaveManager.SaveAndQuit;

        GetNode<MoneyCounter>("Items/Money/Rows/Label").Follow(_money.Royalties, value => MoneyManager.FormatRoyalties(value));
        _money.Royalties.Changed += UpdateMoney;
        _stores.CountChanged += UpdateNewStoreButton;
        UpdateMoney(_money.Royalties.Total);
    }

    // Deixa de acompanhar os Royalties ao sair da cena
    public override void _ExitTree()
    {
        base._ExitTree();
        _money.Royalties.Changed -= UpdateMoney;
    }

    // Refaz o texto com o preço ao trocar o idioma
    public override void _Notification(int what)
    {
        base._Notification(what);
        if (what == NotificationTranslationChanged && IsNodeReady())
            UpdateNewStoreButton();
    }

    // Abre sempre na lista do menu, mesmo com outra tela no lugar dele. Volta para o grupo em que estava
    public override void Open()
    {
        Attached?.Close();
        if (!IsOpen)
            FitToScreen();

        base.Open();
        StoreGroupManager.Find(GetTree()).Return(this);
    }

    // Ao fechar, sai do grupo, mas o lugar dele fica guardado
    public override void Close()
    {
        if (IsOpen)
            StoreGroupManager.Find(GetTree()).Park(this);

        base.Close();
    }

    // Abre se estiver fechada, e fecha se estiver aberta. Com uma das telas grandes aberta, como a de prestígio, volta dela
    public void Toggle()
    {
        if (CenteredWindow.FindOpen(GetTree()) is { } screen)
            screen.GoBack();
        else if (IsOpen)
            Close();
        else
            Open();
    }

    // Atualiza o que o jogador pode comprar. O valor aparece sozinho no visor
    private void UpdateMoney(double total)
    {
        UpdateNewStoreButton();
    }

    // Mostra o preço da próxima barraca. Fica desligado sem dinheiro ou no limite de barracas
    private void UpdateNewStoreButton()
    {
        _newStoreButton.Text = _stores.CanAddStore ? LanguageManager.Translate("New store {0}", MoneyManager.FormatRoyaltyPrice(_stores.NextPrice)) : "Max stores";
        bool wasDisabled = _newStoreButton.Disabled;
        _newStoreButton.Disabled = !_stores.CanAddStore || _money.Royalties.Total < _stores.NextPrice;

        // Chama a atenção quando o dinheiro passa a dar
        if (wasDisabled && !_newStoreButton.Disabled)
            Juice.Of(_newStoreButton).Punch(0.12f);
    }
}
