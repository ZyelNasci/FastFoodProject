using Godot;

// Janela do menu principal: dinheiro total, compra de barraca, settings e fechar o jogo
public partial class MainMenuWindow : PopupWindow
{
    private const string GroupName = "MainMenuWindow";

    private MoneyManager _money;
    private WindowManager _windowManager;
    private StoreManager _stores;
    private Label _moneyLabel;
    private Button _newStoreButton;
    private Button _alwaysOnTopButton;
    private Control[] _pages;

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
        _windowManager = GetNode<WindowManager>("/root/WindowManager");
        _stores = GetNode<StoreManager>("../StoreManager");
        _moneyLabel = GetNode<Label>("Pages/Main/Money/Label");
        _newStoreButton = GetNode<Button>("Pages/Main/NewStoreButton");
        _alwaysOnTopButton = GetNode<Button>("Pages/Settings/AlwaysOnTopButton");
        _pages = new[] { GetNode<Control>("Pages/Main"), GetNode<Control>("Pages/Settings"), GetNode<Control>("Pages/ConfirmReset") };

        ConnectButton("Main/NewStoreButton", _stores.TryBuyStore);
        ConnectButton("Main/SettingsButton", () => ShowPage(1));
        ConnectButton("Main/QuitButton", SaveManager.SaveAndQuit);
        ConnectButton("Settings/AlwaysOnTopButton", ToggleAlwaysOnTop);
        ConnectButton("Settings/ResetButton", () => ShowPage(2));
        ConnectButton("Settings/BackButton", () => ShowPage(0));
        ConnectButton("ConfirmReset/EraseButton", SaveManager.ResetProgress);
        ConnectButton("ConfirmReset/CancelButton", () => ShowPage(1));

        _money.TotalChanged += UpdateMoney;
        _stores.CountChanged += UpdateNewStoreButton;
        UpdateMoney(_money.Total);
        UpdateAlwaysOnTopText();
    }

    // Deixa de acompanhar o dinheiro ao sair da cena
    public override void _ExitTree()
    {
        base._ExitTree();
        _money.TotalChanged -= UpdateMoney;
    }

    // Abre sempre na primeira página
    public override void Open()
    {
        ShowPage(0);
        base.Open();
    }

    // Abre se estiver fechada, e fecha se estiver aberta
    public void Toggle()
    {
        if (Visible)
            Close();
        else
            Open();
    }

    // Liga um botão de uma página a uma ação
    private void ConnectButton(string path, System.Action action)
    {
        GetNode<Button>("Pages/" + path).Pressed += action;
    }

    // Mostra só a página pedida
    private void ShowPage(int index)
    {
        for (int i = 0; i < _pages.Length; i++)
            _pages[i].Visible = i == index;
    }

    // Mostra o dinheiro do jogador e atualiza o que ele pode comprar
    private void UpdateMoney(double total)
    {
        _moneyLabel.Text = MoneyManager.Format(total);
        UpdateNewStoreButton();
    }

    // Mostra o preço da próxima barraca. Fica desligado sem dinheiro ou no limite de barracas
    private void UpdateNewStoreButton()
    {
        _newStoreButton.Text = _stores.CanAddStore ? "New store " + MoneyManager.Format(_stores.NextPrice) : "Max stores";
        _newStoreButton.Disabled = !_stores.CanAddStore || _money.Total < _stores.NextPrice;
    }

    // Troca a opção de a janela ficar sempre no topo
    private void ToggleAlwaysOnTop()
    {
        _windowManager.SetAlwaysOnTop(!_windowManager.IsAlwaysOnTop);
        UpdateAlwaysOnTopText();
    }

    // Mostra se a opção está ligada
    private void UpdateAlwaysOnTopText()
    {
        _alwaysOnTopButton.Text = "Always on top: " + (_windowManager.IsAlwaysOnTop ? "On" : "Off");
    }
}
