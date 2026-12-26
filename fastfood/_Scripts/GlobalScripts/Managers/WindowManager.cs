using Godot;

// Autoload. Mantém a janela transparente, sem borda e do tamanho da tela.
// Depende de Project Settings > Display > Window: Transparent e Always on Top ligados
public partial class WindowManager : Node
{
    private const string AlwaysOnTopKey = "always_on_top";

    // Diz se a janela fica na frente dos outros programas
    public bool IsAlwaysOnTop { get; private set; }

    private SaveManager _save;
    private int _lastScreen = -1;
    private bool _wasMinimized;
    private WindowKeeper _keeper;

    // Configura a janela ao abrir o jogo
    public override void _Ready()
    {
        GetViewport().TransparentBg = true;
        DisplayServer.WindowSetMode(DisplayServer.WindowMode.Maximized);
        DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.Borderless, true);
        DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.ResizeDisabled, true);

        _keeper = new WindowKeeper();
        _save = GetNode<SaveManager>("/root/SaveManager");
        ApplyAlwaysOnTop(_save.Data.GetValue(SaveManager.SettingsSection, AlwaysOnTopKey, true).AsBool());

        GetViewport().SizeChanged += RefreshTransparency;
    }

    // Percebe quando a janela volta da barra de tarefas, como depois do Windows + D
    public override void _Process(double delta)
    {
        // O Godot volta com o tamanho da tela inteira, mas a janela não cobre a barra de tarefas. O desenho ficaria
        // fora do lugar do clique, e nada responderia ao mouse
        bool isMinimized = DisplayServer.WindowGetMode() == DisplayServer.WindowMode.Minimized;
        if (_wasMinimized && !isMinimized)
            ResetBorder();

        // Sempre no topo, o jogo volta sozinho se algo esconder ele mesmo assim
        if (IsAlwaysOnTop)
            _keeper.Check();

        _wasMinimized = isMinimized;
    }

    // Liga ou desliga a janela sempre no topo e salva a escolha
    public void SetAlwaysOnTop(bool enabled)
    {
        ApplyAlwaysOnTop(enabled);
        _save.Data.SetValue(SaveManager.SettingsSection, AlwaysOnTopKey, enabled);
        _save.RequestSave();
    }

    // Aplica a escolha na janela. Sempre no topo, ela também não pode ser minimizada, para continuar na tela com o Windows + D
    private void ApplyAlwaysOnTop(bool enabled)
    {
        IsAlwaysOnTop = enabled;
        DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.AlwaysOnTop, enabled);
        DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.MinimizeDisabled, enabled);

        // Cada troca acima tira uns pixels do tamanho que o Godot conhece
        ResetBorder();
    }

    // Refaz a borda quando a janela troca de monitor, para ela não perder a transparência
    private void RefreshTransparency()
    {
        // Ligar e desligar a borda muda o tamanho da janela e emite SizeChanged de novo (até depois que o método termina).
        // Atualizar só quando o monitor muda evita um ciclo sem fim
        int screen = DisplayServer.WindowGetCurrentScreen();
        if (screen == _lastScreen) return;

        _lastScreen = screen;
        ResetBorder();
    }

    // Põe e tira a borda, para o Windows e o Godot concordarem de novo sobre o tamanho e a transparência da janela
    private static void ResetBorder()
    {
        DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.Borderless, false);
        DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.Borderless, true);
    }
}
