using Godot;

// Janela de settings, colada no menu principal: sempre no topo e apagar o progresso
public partial class SettingsWindow : AttachedWindow
{
    private const string GroupName = "SettingsWindow";

    private WindowManager _windowManager;
    private Button _alwaysOnTopButton;
    private Control _options;
    private Control _confirmReset;

    // Procura a janela de settings na cena
    public static SettingsWindow Find(SceneTree tree)
    {
        return tree.GetFirstNodeInGroup(GroupName) as SettingsWindow;
    }

    // Liga os botões
    public override void _Ready()
    {
        base._Ready();
        AddToGroup(GroupName);
        _windowManager = GetNode<WindowManager>("/root/WindowManager");
        _options = GetNode<Control>("Pages/Settings");
        _confirmReset = GetNode<Control>("Pages/ConfirmReset");
        _alwaysOnTopButton = GetNode<Button>("Pages/Settings/AlwaysOnTopButton");

        _alwaysOnTopButton.Pressed += ToggleAlwaysOnTop;
        GetNode<Button>("Pages/Settings/ResetButton").Pressed += () => AskReset(true);
        GetNode<Button>("Pages/ConfirmReset/EraseButton").Pressed += SaveManager.ResetProgress;
        GetNode<Button>("Pages/ConfirmReset/CancelButton").Pressed += () => AskReset(false);
        UpdateAlwaysOnTopText();
    }

    // Abre colada no menu principal, sempre nas opções
    public void OpenFor(MainMenuWindow menu)
    {
        AskReset(false);
        AttachTo(menu);
    }

    // Mostra a pergunta antes de apagar o progresso, ou volta para as opções
    private void AskReset(bool ask)
    {
        _options.Visible = !ask;
        _confirmReset.Visible = ask;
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
