using Godot;

// Janela do menu principal: dinheiro total, compra de barraca, fechar o jogo e as janelas de upgrades, de comidas, de skins, de settings e de eventos
public partial class MainMenuWindow : PopupWindow
{
    private const string GroupName = "MainMenuWindow";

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
        GetNode<Button>("Items/UpgradesButton").Pressed += () => BulkShopWindow.Find(GetTree()).OpenFor(this, ShopSection.Upgrades);
        GetNode<Button>("Items/FoodsButton").Pressed += () => BulkShopWindow.Find(GetTree()).OpenFor(this, ShopSection.Foods);
        GetNode<Button>("Items/SkinsButton").Pressed += () => SkinShopWindow.Find(GetTree()).OpenFor(this);
        GetNode<Button>("Items/SettingsButton").Pressed += () => SettingsWindow.Find(GetTree()).OpenFor(this);
        GetNode<Button>("Items/EventsButton").Pressed += () => EventsWindow.Find(GetTree()).OpenFor(this);
        GetNode<Button>("Items/QuitButton").Pressed += SaveManager.SaveAndQuit;

        _money.TotalChanged += UpdateMoney;
        _stores.CountChanged += UpdateNewStoreButton;
        UpdateMoney(_money.Total);
    }

    // Deixa de acompanhar o dinheiro ao sair da cena
    public override void _ExitTree()
    {
        base._ExitTree();
        _money.TotalChanged -= UpdateMoney;
    }

    // Refaz o texto com o preço ao trocar o idioma
    public override void _Notification(int what)
    {
        base._Notification(what);
        if (what == NotificationTranslationChanged && IsNodeReady())
            UpdateNewStoreButton();
    }

    // Abre se estiver fechada, e fecha se estiver aberta
    public void Toggle()
    {
        if (IsOpen)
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
        _newStoreButton.Text = _stores.CanAddStore ? LanguageManager.Translate("New store {0}", MoneyManager.Format(_stores.NextPrice)) : "Max stores";
        bool wasDisabled = _newStoreButton.Disabled;
        _newStoreButton.Disabled = !_stores.CanAddStore || _money.Total < _stores.NextPrice;

        // Chama a atenção quando o dinheiro passa a dar
        if (wasDisabled && !_newStoreButton.Disabled)
            Juice.Of(_newStoreButton).Punch(0.12f);
    }
}
