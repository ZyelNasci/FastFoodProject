using Godot;
using System.Linq;

// Sorteia um evento de tempos em tempos, com o jogo aberto, e controla o que está acontecendo. Fica na cena principal
public partial class GameEventManager : Node
{
    private const string GroupName = "GameEventManager";

    /// <summary>Tempos dos eventos.</summary>
    [Export] public GameEventSettings Settings { get; private set; }

    /// <summary>Cena do aviso com o nome do evento.</summary>
    [Export] public PackedScene BannerScene { get; private set; }

    // Evento que está acontecendo
    public GameEvent Current { get; private set; }

    // Tempo até o próximo evento ou, durante um, até ele acabar, em segundos
    public double Remaining { get; private set; }

    private readonly Earthquake _earthquake = new();

    // Procura quem controla os eventos na cena
    public static GameEventManager Find(SceneTree tree)
    {
        return tree.GetFirstNodeInGroup(GroupName) as GameEventManager;
    }

    // Começa a contar o primeiro evento
    public override void _Ready()
    {
        AddToGroup(GroupName);
        Wait();
    }

    // Conta o tempo, e mantém todas as barracas no evento, até as compradas no meio dele
    public override void _Process(double delta)
    {
        Remaining -= delta;
        if (Remaining <= 0)
        {
            if (Current == GameEvent.None)
                Start(GD.Randf() < 0.5f ? GameEvent.RushHour : GameEvent.Earthquake);
            else
                Wait();
        }

        var stores = GetTree().GetNodesInGroup(FoodStore.GroupName).OfType<FoodStore>().ToList();
        foreach (FoodStore store in stores)
            store.SetRush(Current == GameEvent.RushHour);

        if (Current == GameEvent.Earthquake)
            _earthquake.Advance(stores, (float)delta, (float)Remaining);
    }

    // Começa um evento agora. Se houver outro acontecendo, ele acaba
    public void Start(GameEvent gameEvent)
    {
        Current = gameEvent;
        bool isEarthquake = gameEvent == GameEvent.Earthquake;
        Remaining = isEarthquake ? Settings.EarthquakeDuration : Settings.RushHourDuration;
        if (isEarthquake)
            _earthquake.Begin();

        SoundManager.Play(isEarthquake ? Sfx.Land : Sfx.Fanfare, isEarthquake ? 0.4f : 1f);
        var banner = BannerScene.Instantiate<EventBanner>();
        GetTree().CurrentScene.AddChild(banner);
        banner.Play(isEarthquake ? "Earthquake!" : "Rush hour!");
    }

    // Volta ao normal e sorteia o tempo até o próximo
    private void Wait()
    {
        Current = GameEvent.None;
        Remaining = GD.RandRange((double)Settings.MinDelay, Settings.MaxDelay);
    }
}
