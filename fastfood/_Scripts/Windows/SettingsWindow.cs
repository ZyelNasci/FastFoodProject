using Godot;

// Tela de settings, no lugar do menu principal: idioma, volume, sempre no topo, grupos de lojas e apagar o progresso
public partial class SettingsWindow : AttachedWindow
{
    private const string GroupName = "SettingsWindow";

    // Quanto o volume muda a cada clique
    private const float VolumeStep = 0.25f;

    private WindowManager _windowManager;
    private SoundManager _soundManager;
    private StoreGroupManager _groupManager;
    private LanguageManager _languageManager;
    private Button _languageButton;
    private Button _volumeButton;
    private Button _alwaysOnTopButton;
    private Button _groupsButton;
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
        _soundManager = GetNode<SoundManager>("/root/SoundManager");
        _groupManager = StoreGroupManager.Find(GetTree());
        _languageManager = GetNode<LanguageManager>("/root/LanguageManager");
        _languageButton = GetNode<Button>("Pages/Settings/LanguageButton");
        _volumeButton = GetNode<Button>("Pages/Settings/VolumeButton");
        _options = GetNode<Control>("Pages/Settings");
        _confirmReset = GetNode<Control>("Pages/ConfirmReset");
        _alwaysOnTopButton = GetNode<Button>("Pages/Settings/AlwaysOnTopButton");
        _groupsButton = GetNode<Button>("Pages/Settings/GroupsButton");

        _languageButton.Pressed += StepLanguage;
        _volumeButton.Pressed += StepVolume;
        _alwaysOnTopButton.Pressed += ToggleAlwaysOnTop;
        _groupsButton.Pressed += ToggleGroups;
        GetNode<Button>("Pages/Settings/ResetButton").Pressed += () => AskReset(true);
        GetNode<Button>("Pages/ConfirmReset/EraseButton").Pressed += SaveManager.ResetProgress;
        GetNode<Button>("Pages/ConfirmReset/CancelButton").Pressed += () => AskReset(false);
        InfoBalloon.Attach(_alwaysOnTopButton, () => new InfoText(
            LanguageManager.Translate("Always on top"),
            LanguageManager.Translate("Keeps the game in front of the other windows of the computer, even with Windows + D.")));
        InfoBalloon.Attach(_groupsButton, () => new InfoText(
            LanguageManager.Translate("Store groups"),
            LanguageManager.Translate("Stores placed side by side form a group and move together.")));
        UpdateTexts();
    }

    // Abre no lugar do menu principal, sempre nas opções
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

    // Passa para o próximo idioma. Os textos se atualizam pela notificação
    private void StepLanguage()
    {
        _languageManager.UseNext();
    }

    // Refaz os textos montados no código ao trocar o idioma
    public override void _Notification(int what)
    {
        base._Notification(what);
        if (what == NotificationTranslationChanged && IsNodeReady())
            UpdateTexts();
    }

    // Mostra o estado de todas as opções
    private void UpdateTexts()
    {
        _languageButton.Text = LanguageManager.Translate("Language: {0}", _languageManager.CurrentName);
        UpdateAlwaysOnTopText();
        UpdateGroupsText();
        UpdateVolumeText();
    }

    // Vai para o próximo volume. Depois do máximo, volta para desligado
    private void StepVolume()
    {
        _soundManager.SetVolume(_soundManager.Volume >= 1f ? 0f : _soundManager.Volume + VolumeStep);
        UpdateVolumeText();
        SoundManager.Play(Sfx.Coin);
    }

    // Mostra o volume atual
    private void UpdateVolumeText()
    {
        _volumeButton.Text = _soundManager.Volume <= 0f
            ? LanguageManager.Translate("Sound: Off")
            : LanguageManager.Translate("Sound: {0}", Mathf.RoundToInt(_soundManager.Volume * 100f) + "%");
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
        _alwaysOnTopButton.Text = LanguageManager.Translate("Always on top: {0}", LanguageManager.Translate(_windowManager.IsAlwaysOnTop ? "On" : "Off"));
    }

    // Troca a opção de as lojas encaixadas formarem grupos
    private void ToggleGroups()
    {
        _groupManager.SetEnabled(!_groupManager.IsEnabled);
        UpdateGroupsText();
    }

    // Mostra se os grupos estão ligados
    private void UpdateGroupsText()
    {
        _groupsButton.Text = LanguageManager.Translate("Store groups: {0}", LanguageManager.Translate(_groupManager.IsEnabled ? "On" : "Off"));
    }
}
