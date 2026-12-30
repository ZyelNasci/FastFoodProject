using Godot;
using System.Collections.Generic;
using System.Linq;

// Animação do prestígio: os menus fecham, os clientes vão embora e um portal abre no meio da tela e suga as barracas, uma por uma,
// com as comidas. Só quando ele some é que o prestígio acontece, então fechar o jogo no meio não perde nada
public partial class PrestigePortal : Node2D
{
    private const string GroupName = "PrestigePortal";

    // O que está sendo sugado passa na frente do portal, que fica na frente de todo o resto
    private const int PortalZIndex = 30;
    private const int PulledZIndex = 32;

    // Tempo para os clientes irem embora antes de o portal abrir, e com ele aberto antes da primeira barraca, em segundos
    private const float GoodbyeTime = 0.7f;
    private const float OpenTime = 0.8f;
    private const float CloseTime = 0.45f;

    // Intervalo entre uma comida e outra da mesma barraca, em segundos
    private const float FoodInterval = 0.1f;

    // Voltas que as coisas dão em torno do portal e em torno delas mesmas, em radianos
    private const float OrbitAngle = 2.2f;
    private const float SpinAngle = 3.5f;

    // Parte da altura da tela que o portal ocupa
    private const float ScreenShare = 0.36f;

    private const float FramesPerSecond = 16f;
    private const int SparkCount = 26;

    private static readonly Color[] SparkColors = { new("8cebff"), new("fff6c8"), new("a48deb") };

    /// <summary>Tempo que uma barraca leva para ser sugada, em segundos.</summary>
    [Export(PropertyHint.Range, "0.2,3,0.05")] public float PullDuration { get; private set; } = 0.85f;

    /// <summary>Tempo máximo para sugar todas, em segundos. Com muitas barracas, uma começa antes de a outra acabar.</summary>
    [Export(PropertyHint.Range, "1,30,0.5")] public float MaxTotalTime { get; private set; } = 8f;

    private readonly List<Pull> _pulls = new();
    private readonly List<FoodStore> _waiting = new();
    private readonly float[] _sparkPhases = new float[SparkCount];
    private PrestigeManager _prestige;
    private Sprite2D _sprite;
    private float _time;
    private float _tugTime;
    private bool _isTugging;

    // Algo que está sendo sugado: o desenho dele sai de um lugar e vai girando até o portal
    private class Pull
    {
        public CanvasItem Item;
        public Transform2D Start;
        public Vector2 Center;
        public float Age;
    }

    // Procura o portal na cena
    public static PrestigePortal Find(SceneTree tree)
    {
        return tree.GetFirstNodeInGroup(GroupName) as PrestigePortal;
    }

    // Começa escondido
    public override void _Ready()
    {
        AddToGroup(GroupName);
        _prestige = GetNode<PrestigeManager>("/root/PrestigeManager");
        _sprite = GetNode<Sprite2D>("Sprite2D");
        ZIndex = PortalZIndex;
        for (int i = 0; i < SparkCount; i++)
            _sparkPhases[i] = GD.Randf();

        Hide();
        SetProcess(false);
    }

    // Devolve o controle ao jogador, até se a cena acabar no meio da animação
    public override void _ExitTree()
    {
        if (!_prestige.IsTraveling) return;

        _prestige.IsTraveling = false;
        GetViewport().GuiDisableInput = false;
    }

    // Começa o prestígio. Não faz nada antes da meta
    public void Begin()
    {
        if (!_prestige.CanPrestige || _prestige.IsTraveling) return;

        _prestige.IsTraveling = true;
        GetViewport().GuiDisableInput = true;
        CloseEverything();

        Position = GetViewportRect().GetCenter().Round();
        _waiting.AddRange(GetTree().GetNodesInGroup(FoodStore.GroupName).OfType<FoodStore>()
            .OrderBy(store => store.VisibleRect.GetCenter().DistanceTo(Position)));
        foreach (FoodStore store in _waiting)
            store.CloseDown();

        PlaySequence();
    }

    // Fecha os menus, os eventos e os grupos
    private void CloseEverything()
    {
        foreach (PopupWindow window in GetParent().GetChildren().OfType<PopupWindow>().Where(window => window.IsOpen))
            window.Close();

        GameEventManager.Find(GetTree()).CloseDown();
        StoreGroupManager.Find(GetTree()).CloseDown();
    }

    // Encadeia a animação inteira
    private void PlaySequence()
    {
        float step = Mathf.Min(PullDuration, MaxTotalTime / _waiting.Count);
        Tween tween = CreateTween();
        tween.TweenInterval(GoodbyeTime);
        tween.TweenCallback(Callable.From(Open));
        tween.TweenInterval(OpenTime);
        foreach (FoodStore store in _waiting.ToList())
        {
            float foodTime = Mathf.Min(FoodInterval * store.CounterFoods.Count, step * 0.4f);
            tween.TweenCallback(Callable.From(() => PullFoods(store)));
            tween.TweenInterval(foodTime);
            tween.TweenCallback(Callable.From(() => PullStore(store)));
            tween.TweenInterval(step - foodTime);
        }

        // A última ainda está no caminho
        tween.TweenInterval(PullDuration - step * 0.6f + 0.25f);
        tween.TweenCallback(Callable.From(Close));
        tween.TweenInterval(CloseTime);
        tween.TweenCallback(Callable.From(_prestige.TryPrestige));
    }

    // Abre o portal, e as barracas ficam presas no lugar
    private void Open()
    {
        foreach (FoodStore store in _waiting)
            store.Freeze();

        int scale = Mathf.Max(Mathf.FloorToInt(GetViewportRect().Size.Y * ScreenShare / _sprite.Texture.GetHeight()), 1);
        Scale = Vector2.One * scale;
        Show();
        SetProcess(true);
        _isTugging = true;
        SoundManager.Play(Sfx.Portal);
        Juice.Of(_sprite).PopIn();
        PixelBurst.Play(this, BurstType.Sparkles, Vector2.Zero, 4f);
    }

    // Solta as comidas de uma barraca, até as caídas fora dela, uma logo depois da outra
    private void PullFoods(FoodStore store)
    {
        float delay = 0f;
        foreach (Food food in store.CounterFoods.Where(food => IsInstanceValid(food)).ToList())
        {
            food.Freeze();
            food.ZIndex = PulledZIndex;
            StartPull(food, food.GlobalPosition, delay);
            delay += FoodInterval;
        }

        SoundManager.Play(Sfx.Suck, 1.5f, -8f);
    }

    // Começa a sugar uma barraca
    private void PullStore(FoodStore store)
    {
        _waiting.Remove(store);

        // O desenho passa a ser só da animação
        Juice.Of(store).ProcessMode = ProcessModeEnum.Disabled;
        store.ZIndex = PulledZIndex;
        StartPull(store, store.VisibleRect.GetCenter(), 0f);
        SoundManager.Play(Sfx.Suck);
    }

    // Põe algo no caminho do portal, depois do delay, em segundos
    private void StartPull(Node2D item, Vector2 center, float delay)
    {
        _pulls.Add(new Pull { Item = item, Start = item.GlobalTransform, Center = center, Age = -delay });
    }

    // Fecha o portal com um clarão
    private void Close()
    {
        _isTugging = false;
        SoundManager.Play(Sfx.PortalClose);
        PixelBurst.Play(GetParent(), BurstType.Sparkles, Position, 6f, scale: Scale.X);
        Tween tween = CreateTween().SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.In);
        tween.TweenProperty(this, "scale", Vector2.Zero, CloseTime * 0.8f);
        tween.TweenCallback(Callable.From(Hide));
    }

    // Gira o portal, puxa o que está no caminho e treme as barracas que ainda esperam
    public override void _Process(double delta)
    {
        const float tugInterval = 0.09f;
        _time += (float)delta;
        _sprite.Frame = (int)(_time * FramesPerSecond) % _sprite.Hframes;
        QueueRedraw();

        foreach (Pull pull in _pulls.ToList())
            Advance(pull, (float)delta);

        _tugTime -= (float)delta;
        if (!_isTugging || _tugTime > 0f) return;

        _tugTime = tugInterval;
        foreach (FoodStore store in _waiting)
        {
            Vector2 toPortal = store.GlobalPosition.DirectionTo(Position);
            Juice.Of(store).Shake(toPortal * (float)GD.RandRange(0.5, 2.0) + new Vector2((float)GD.RandRange(-0.7, 0.7), (float)GD.RandRange(-0.7, 0.7)));
        }
    }

    // Leva algo até o portal, girando e diminuindo por igual, sem deformar. Só o desenho anda: a posição que vai para o save não muda
    private void Advance(Pull pull, float delta)
    {
        pull.Age += delta;
        if (pull.Age <= 0f) return;

        float progress = Mathf.Min(pull.Age / PullDuration, 1f);
        if (progress >= 1f)
        {
            _pulls.Remove(pull);
            pull.Item.Hide();
            Swallow(pull.Item is FoodStore);
            return;
        }

        // Começa devagar e acelera
        float path = progress * progress * progress;
        Vector2 offset = (pull.Center - Position).Rotated(path * OrbitAngle) * (1f - path);
        float size = Mathf.Max(1f - Mathf.Pow(progress, 2.5f), 0.01f);
        var movement = new Transform2D(path * SpinAngle, Vector2.One * size, 0f, Position + offset);
        RenderingServer.CanvasItemSetTransform(pull.Item.GetCanvasItem(), movement.TranslatedLocal(-pull.Center) * pull.Start);
    }

    // O portal engole algo: dá um pulo e solta faíscas
    private void Swallow(bool isStore)
    {
        Juice.Of(_sprite).Punch(isStore ? 0.18f : 0.06f);
        PixelBurst.Play(this, BurstType.Sparkles, Vector2.Zero, isStore ? 3f : 1f);
        SoundManager.Play(Sfx.Land, isStore ? 0.6f : 1.2f, isStore ? -2f : -10f);
    }

    // Desenha as faíscas que caem em espiral para dentro do portal
    public override void _Draw()
    {
        if (!_isTugging) return;

        float radius = _sprite.Texture.GetHeight() / 2f;
        for (int i = 0; i < SparkCount; i++)
        {
            float progress = Mathf.PosMod(_time * 0.9f + _sparkPhases[i], 1f);
            float distance = Mathf.Lerp(radius * 1.9f, radius * 0.9f, progress * progress);
            Vector2 point = Vector2.FromAngle(i * Mathf.Tau / SparkCount * 5f + progress * 1.6f) * distance;
            Color color = SparkColors[i % SparkColors.Length];
            DrawRect(new Rect2(point.Round(), Vector2.One * (i % 3 == 0 ? 2f : 1f)), new Color(color, Mathf.Min(progress * 3f, 1f)));
        }
    }
}
