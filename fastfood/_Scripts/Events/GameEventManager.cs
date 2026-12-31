using Godot;
using System.Collections.Generic;
using System.Linq;

// Sorteia um evento de tempos em tempos, com o jogo aberto, vende eventos e controla os que estão acontecendo, que podem ser vários.
// Fica na cena principal
public partial class GameEventManager : Node
{
    private const string GroupName = "GameEventManager";

    /// <summary>Ajustes que valem para todos os eventos.</summary>
    [Export] public GameEventSettings Settings { get; private set; }

    /// <summary>Cena do aviso com o nome do evento.</summary>
    [Export] public PackedScene BannerScene { get; private set; }

    /// <summary>Cena do botão do evento Botão de dinheiro.</summary>
    [Export] public PackedScene MoneyButtonScene { get; private set; }

    // Tempo até o próximo evento sorteado, em segundos. Os comprados não mudam ele
    public double NextDelay { get; private set; }

    // Preços e esperas da loja de eventos
    public EventShop Shop { get; private set; }

    // Botão de dinheiro que está na tela, ou nulo
    public MoneyButton Button { get; private set; }

    // Eventos que estão acontecendo, com o tempo que falta para cada um acabar, em segundos
    private readonly Dictionary<GameEvent, double> _active = new();

    private readonly Earthquake _earthquake = new();
    private PrestigeManager _prestige;
    private ContentCatalog _catalog;
    private SaveManager _save;

    // Procura quem controla os eventos na cena
    public static GameEventManager Find(SceneTree tree)
    {
        return tree.GetFirstNodeInGroup(GroupName) as GameEventManager;
    }

    // Começa a contar o primeiro evento, e anuncia o universo novo depois de um prestígio
    public override void _Ready()
    {
        AddToGroup(GroupName);
        _prestige = GetNode<PrestigeManager>("/root/PrestigeManager");
        _catalog = GetNode<ContentCatalog>("/root/ContentCatalog");
        Shop = new EventShop(GetNode<MoneyManager>("/root/MoneyManager").Royalties, _prestige);
        Shop.Load(_save.Data);
        Wait();
        if (_prestige.ConsumeArrival())
            Callable.From(AnnounceUniverse).CallDeferred();
    }

    // Passa a participar do save
    public override void _EnterTree()
    {
        _save = GetNode<SaveManager>("/root/SaveManager");
        _save.Saving += WriteSave;
    }

    // Deixa de participar do save
    public override void _ExitTree()
    {
        _save.Saving -= WriteSave;
    }

    // Conta os tempos, e mantém todas as barracas nos eventos, até as compradas no meio deles
    public override void _Process(double delta)
    {
        Shop.Advance(delta);
        foreach (GameEvent type in _active.Keys.ToList())
        {
            _active[type] -= delta;
            if (_active[type] <= 0.0)
                Stop(type);
        }

        NextDelay -= delta;
        if (NextDelay <= 0.0)
        {
            Start(_catalog.Events[GD.RandRange(0, _catalog.Events.Count - 1)]);
            Wait();
        }

        var stores = GetTree().GetNodesInGroup(FoodStore.GroupName).OfType<FoodStore>().ToList();
        foreach (FoodStore store in stores)
            store.SetRush(IsActive(GameEvent.RushHour));

        if (IsActive(GameEvent.Earthquake))
            _earthquake.Advance(stores, (float)delta, (float)GetRemaining(GameEvent.Earthquake));
    }

    // Diz se um evento está acontecendo
    public bool IsActive(GameEvent type)
    {
        return _active.ContainsKey(type);
    }

    // Quanto falta para um evento acabar, em segundos. Zero se ele não está acontecendo
    public double GetRemaining(GameEvent type)
    {
        return _active.GetValueOrDefault(type);
    }

    // Compra um evento, que começa na hora. Não faz nada sem Royalties ou durante a espera
    public void TryBuy(GameEventData gameEvent)
    {
        if (!Shop.TryBuy(gameEvent)) return;

        Start(gameEvent);
        _save.RequestSave();
    }

    // Começa um evento agora, junto com os que já estão acontecendo. Se ele mesmo já está, dura mais
    public void Start(GameEventData gameEvent)
    {
        GetNode<AchievementManager>("/root/AchievementManager").Add(AchievementType.EventsSeen);
        bool isNew = !IsActive(gameEvent.Type);
        _active[gameEvent.Type] = GetRemaining(gameEvent.Type) + gameEvent.Duration;
        bool isEarthquake = gameEvent.Type == GameEvent.Earthquake;
        if (isNew && isEarthquake)
            _earthquake.Begin();
        else if (isNew && gameEvent.Type == GameEvent.MoneyButton)
            OpenButton();

        SoundManager.Play(isEarthquake ? Sfx.Land : Sfx.Fanfare, isEarthquake ? 0.4f : 1f);
        ShowBanner(gameEvent.BannerText);
    }

    // Acaba todos os eventos e não começa mais nenhum, porque as barracas vão para outro universo
    public void CloseDown()
    {
        ProcessMode = ProcessModeEnum.Disabled;
        foreach (GameEvent type in _active.Keys.ToList())
            Stop(type);
    }

    // Acaba um evento, sem mexer nos outros
    private void Stop(GameEvent type)
    {
        _active.Remove(type);
        if (type == GameEvent.MoneyButton)
            CloseButton();
    }

    // Põe o Botão de dinheiro na tela
    private void OpenButton()
    {
        Button = MoneyButtonScene.Instantiate<MoneyButton>();
        Button.Setup(Settings.ButtonPressRate);
        GetTree().CurrentScene.AddChild(Button);
    }

    // Tira o Botão de dinheiro da tela
    private void CloseButton()
    {
        Button.Close();
        Button = null;
    }

    // Mostra um texto grande no alto da tela
    private void ShowBanner(string text)
    {
        var banner = BannerScene.Instantiate<EventBanner>();
        GetTree().CurrentScene.AddChild(banner);
        banner.Play(text);
    }

    // Mostra o nome do universo em que o jogador acabou de chegar
    private void AnnounceUniverse()
    {
        SoundManager.Play(Sfx.Fanfare);
        ShowBanner(LanguageManager.Translate("Universe: {0}", LanguageManager.Translate(_prestige.Current.DisplayName)));
    }

    // Sorteia o tempo até o próximo evento. A vantagem de eventos deixa ele mais curto
    private void Wait()
    {
        NextDelay = GD.RandRange((double)Settings.MinDelay, Settings.MaxDelay) / (1.0 + _prestige.GetBonus(PerkType.EventFrequency));
    }

    // Guarda o que é da loja de eventos
    private void WriteSave(ConfigFile data)
    {
        Shop.Save(data);
    }
}
