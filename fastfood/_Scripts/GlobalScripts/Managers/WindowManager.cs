using Godot;
using System.Collections.Generic;
using System.Linq;

// Autoload. Mantém a janela transparente, sem borda e cobrindo todos os monitores, para as barracas poderem ir de um para o outro.
// Depende de Project Settings > Display > Window: Transparent e Always on Top ligados
public partial class WindowManager : Node
{
    private const string AlwaysOnTopKey = "always_on_top";

    // Tempo entre uma conferida e outra nos monitores, em segundos
    private const double ScreenCheckInterval = 1.0;

    // Diz se a janela fica na frente dos outros programas
    public bool IsAlwaysOnTop { get; private set; }

    private SaveManager _save;
    private List<Rect2I> _screens = new();
    private double _screenCheck;
    private bool _wasMinimized;
    private WindowKeeper _keeper;

    // Configura a janela ao abrir o jogo
    public override void _Ready()
    {
        GetViewport().TransparentBg = true;
        DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
        DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.Borderless, true);
        DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.ResizeDisabled, true);

        CheckScreens();
        _keeper = new WindowKeeper();
        _save = GetNode<SaveManager>("/root/SaveManager");
        ApplyAlwaysOnTop(_save.Data.GetValue(SaveManager.SettingsSection, AlwaysOnTopKey, true).AsBool());
    }

    // Percebe quando a janela volta da barra de tarefas, como depois do Windows + D
    public override void _Process(double delta)
    {
        // O Godot pode voltar com outro tamanho. O desenho ficaria fora do lugar do clique, e nada responderia ao mouse
        bool isMinimized = DisplayServer.WindowGetMode() == DisplayServer.WindowMode.Minimized;
        if (_wasMinimized && !isMinimized)
            ResetBorder();

        // Sempre no topo, o jogo volta sozinho se algo esconder ele mesmo assim
        if (IsAlwaysOnTop)
            _keeper.Check();

        _wasMinimized = isMinimized;

        _screenCheck -= delta;
        if (_screenCheck > 0 || isMinimized) return;

        _screenCheck = ScreenCheckInterval;
        CheckScreens();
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

    // Percebe quando os monitores mudam e ajusta a janela a eles
    private void CheckScreens()
    {
        List<Rect2I> screens = DesktopArea.FindScreens();
        if (screens.Count == 0 || screens.SequenceEqual(_screens)) return;

        _screens = screens;
        ResetBorder();

        // O 0, 0 do jogo fica no canto do monitor principal, e não no da janela
        Vector2 scale = DesktopArea.GetWindowScale();
        Vector2I origin = _screens[0].Position;
        GetWindow().CanvasTransform = new Transform2D(0f, ((origin - GetWindowArea().Position) / scale).Round());
        Screens.Set(_screens.Select(screen => new Rect2(((screen.Position - origin) / scale).Round(), (screen.Size / scale).Floor())).ToList());
    }

    // Área que cobre todos os monitores
    private Rect2I GetWindowArea()
    {
        return _screens.Aggregate((a, b) => a.Merge(b));
    }

    // Põe e tira a borda, para o Windows e o Godot concordarem de novo sobre a transparência da janela, e põe ela no lugar
    private void ResetBorder()
    {
        DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.Borderless, false);
        DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.Borderless, true);
        if (_screens.Count == 0) return;

        DesktopArea.PlaceWindow(GetWindowArea());
    }
}
