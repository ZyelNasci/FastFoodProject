using Godot;

// Só para testes: tela no lugar do menu principal que começa os eventos na hora e mostra quanto falta para o próximo
public partial class EventsWindow : AttachedWindow
{
    private const string GroupName = "EventsWindow";

    private GameEventManager _events;
    private Label _timer;

    // Procura a janela de eventos na cena
    public static EventsWindow Find(SceneTree tree)
    {
        return tree.GetFirstNodeInGroup(GroupName) as EventsWindow;
    }

    // Liga os botões
    public override void _Ready()
    {
        base._Ready();
        AddToGroup(GroupName);
        _events = GameEventManager.Find(GetTree());
        _timer = GetNode<Label>("Items/Timer");
        GetNode<Button>("Items/RushHourButton").Pressed += () => _events.Start(GameEvent.RushHour);
        GetNode<Button>("Items/EarthquakeButton").Pressed += () => _events.Start(GameEvent.Earthquake);
    }

    // Abre no lugar do menu principal
    public void OpenFor(MainMenuWindow menu)
    {
        AttachTo(menu);
    }

    // Mostra o tempo até o próximo evento, ou até o atual acabar
    public override void _Process(double delta)
    {
        base._Process(delta);
        int seconds = Mathf.CeilToInt(_events.Remaining);
        string label = _events.Current == GameEvent.None ? "Next event {0}" : "Ends in {0}";
        _timer.Text = LanguageManager.Translate(label, $"{seconds / 60}:{seconds % 60:00}");
    }
}
