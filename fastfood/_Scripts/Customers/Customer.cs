using Godot;
using System.Collections.Generic;
using System.Linq;

// Um cliente. Mostra o pedido, recebe os produtos na cabeça e vai embora quando o último some atrás do balcão
public partial class Customer : Area2D
{
    // Avisa que o pedido acabou e o cliente está indo embora
    [Signal] public delegate void OrderCompletedEventHandler();

    // Avisa que o cliente saiu da tela
    [Signal] public delegate void LeftEventHandler();

    /// <summary>Quanto o cliente sobe ao chegar e desce ao sair, em pixels.</summary>
    [Export] public float HiddenOffset { get; private set; } = 76f;

    /// <summary>Duração da chegada e da saída, em segundos.</summary>
    [Export] public float MoveDuration { get; private set; } = 0.35f;

    /// <summary>Até onde o balão pode ir para cada lado, em pixels, a partir do meio da barraca.</summary>
    [Export] public float BubbleLimit { get; private set; } = 69f;

    // Diz se ele já fez o pedido e está esperando
    public bool IsWaiting { get; private set; }

    // Barraca onde ele está
    public FoodStore Store { get; set; }

    // Lugar dele na barraca
    public Vector2 Place { get; set; }

    // Volume dos sons deste cliente, em decibéis. A barraca com Atendente deixa mais baixo
    public float SoundVolume { get; set; }

    // Diz se é um cliente VIP, que é dourado e paga mais
    public bool IsVip { get; set; }

    // Diz se ele pediu as três categorias: prato principal, acompanhamento e bebida
    public bool IsFullOrder { get; private set; }

    // Quanto ele já pagou
    public double Paid { get; private set; }

    // Diz se só falta um produto sumir atrás do balcão para o pedido acabar
    public bool IsFinishing => _pending.Count == 0 && _itemsFalling == 1;

    // Tempo mínimo e máximo entre as mexidas de quem está esperando, em segundos
    private const double MinFidgetDelay = 3.0;
    private const double MaxFidgetDelay = 7.0;

    // Tempo entre os brilhos do cliente VIP, em segundos
    private const double VipSparkleDelay = 0.8;

    // Quantas entregas do mesmo pedido deixam o som mais agudo, para ele não ficar fino demais num pedido grande
    private const int MaxPitchSteps = 5;

    private readonly List<FoodData> _pending = new();
    private SpeechBubble _bubble;
    private Juice _body;
    private float _voice;
    private double _fidgetDelay;
    private double _sparkleDelay;
    private int _itemsFalling;
    private int _itemsReceived;
    private bool _isLeaving;
    private Tween _movement;

    // Começa com o balão escondido e sorteia o tom da voz
    public override void _Ready()
    {
        _bubble = GetNode<SpeechBubble>("SpeechBubble");
        _bubble.Hide();
        _bubble.MinX = -BubbleLimit - Place.X;
        _bubble.MaxX = BubbleLimit - Place.X;

        // O pé fica parado, porque a imagem termina logo abaixo da borda do balcão
        var appearance = GetNode<CustomerAppearance>("Appearance");
        _body = Juice.Of(appearance);
        _body.Pivot = new Vector2(0f, appearance.GetNode<Sprite2D>("Body").Texture.GetHeight() / 2f);
        _voice = (float)GD.RandRange(0.75, 1.5);
        _fidgetDelay = MaxFidgetDelay;
        if (IsVip)
            appearance.MakeGolden();
    }

    // De vez em quando se mexe e balança o balão, enquanto espera
    public override void _Process(double delta)
    {
        if (!IsWaiting) return;

        if (IsVip)
            Sparkle(delta);

        _fidgetDelay -= delta;
        if (_fidgetDelay > 0) return;

        _fidgetDelay = GD.RandRange(MinFidgetDelay, MaxFidgetDelay);
        _body.Squash(0.06f);
        _bubble.Wiggle();
    }

    // Solta um brilho de tempo em tempo
    private void Sparkle(double delta)
    {
        _sparkleDelay -= delta;
        if (_sparkleDelay > 0) return;

        _sparkleDelay = VipSparkleDelay;
        PixelBurst.Play(GetParent(), BurstType.Sparkles, HeadPosition, 0.5f);
    }

    // Recebe o pedido, sobe de trás do balcão e mostra o balão
    public void Arrive(IEnumerable<FoodData> order)
    {
        _pending.AddRange(order);
        IsFullOrder = _pending.Select(item => item.Category).Distinct().Count() == System.Enum.GetValues<FoodCategory>().Length;

        Position = Place + Vector2.Down * HiddenOffset;
        Modulate = Colors.Transparent;
        SoundManager.Play(Sfx.Arrive, volumeDb: SoundVolume - 4f);
        _body.Squash(-0.18f);
        MoveTo(Place, Colors.White, Tween.EaseType.Out).TweenCallback(Callable.From(StartWaiting));
    }

    // Centro da cabeça, na posição dentro da barraca
    public Vector2 HeadPosition => Position + GetNode<Node2D>("HeadShape").Position;

    // Quantos produtos ainda faltam no pedido
    public int PendingCount => _pending.Count;

    // Diz se este produto ainda falta no pedido
    public bool Wants(FoodData item)
    {
        return IsWaiting && _pending.Contains(item);
    }

    // Devolve o produto desta categoria que ainda falta no pedido, ou nulo
    public FoodData FindPending(FoodCategory category)
    {
        return _pending.Find(item => item.Category == category);
    }

    // Tenta entregar um produto. Devolve falso se ele não faz parte do que falta no pedido. O volume é o dos sons desta entrega
    public bool TryReceive(FoodData item, float volume)
    {
        if (!IsWaiting) return false;

        if (!_pending.Remove(item))
        {
            Refuse();
            return false;
        }

        _itemsFalling++;
        SoundVolume = volume;

        // Cada produto do mesmo pedido soa mais agudo que o anterior
        SoundManager.Play(Sfx.Deliver, 1f + 0.12f * Mathf.Min(_itemsReceived, MaxPitchSteps), volume);
        _itemsReceived++;
        _body.Squash(0.2f);
        PixelBurst.Play(GetParent(), BurstType.Crumbs, HeadPosition, 1.5f, PixelBurst.GetColors(item.Texture));
        _bubble.TakeItem(item, _pending);

        return true;
    }

    // O jogador pegou um produto: se ele está no pedido, o cliente se anima e o ícone dele cresce
    public void Anticipate(FoodData item)
    {
        if (!Wants(item)) return;

        _body.Squash(-0.08f);
        _bubble.Highlight(item);
    }

    // Um produto na mão do jogador está perto ou longe da cabeça. Se for do pedido, o cliente se estica para pegar
    public void ReactToNear(FoodData item, bool isNear)
    {
        _body.HoldScale(isNear && Wants(item) ? new Vector2(0.95f, 1.08f) : Vector2.One);
    }

    // O jogador soltou o produto: volta ao normal
    public void CalmDown()
    {
        _body.HoldScale(Vector2.One);
        _bubble.Highlight(null);
    }

    // Registra o pagamento de um produto
    public void Pay(double value)
    {
        Paid += value;
    }

    // Um produto entregue sumiu atrás do balcão. Quando some o último, o cliente vai embora
    public void FinishItem()
    {
        _itemsFalling--;
        if (_pending.Count == 0 && _itemsFalling == 0 && !_isLeaving)
            Leave();
    }

    // Vai embora sem receber o que falta, porque a barraca está fechando
    public void Dismiss()
    {
        if (_isLeaving) return;

        _bubble.Hide();
        _body.Squash(-0.2f);
        SoundManager.Play(Sfx.Talk, _voice * 0.8f, SoundVolume - 4f);
        GoAway();
    }

    // Mostra o pedido e passa a aceitar entregas
    private void StartWaiting()
    {
        IsWaiting = true;
        _body.Squash(0.12f);
        _bubble.ShowItems(_pending);
        _bubble.PopIn();
        Speak();
    }

    // Faz um som de fala por produto diferente do pedido
    private void Speak()
    {
        Tween tween = CreateTween();
        foreach (FoodData _ in _pending.Distinct())
        {
            tween.TweenCallback(Callable.From(() =>
                SoundManager.Play(Sfx.Talk, _voice * (float)GD.RandRange(0.85, 1.2), SoundVolume - 4f)));
            tween.TweenInterval(0.09);
        }
    }

    // Balança a cabeça para um produto que não pediu
    private void Refuse()
    {
        SoundManager.Play(Sfx.Refuse, _voice);
        _body.Shake(new Vector2(7f, 0f));
        _bubble.Wiggle();
    }

    // Encerra o pedido e vai embora feliz
    private void Leave()
    {
        SoundManager.Play(Sfx.OrderDone, volumeDb: SoundVolume);
        _body.Squash(-0.2f);
        PixelBurst.Play(GetParent(), BurstType.Hearts, HeadPosition);
        EmitSignal(SignalName.OrderCompleted);
        GoAway();
    }

    // Para de esperar, desce para trás do balcão e some
    private void GoAway()
    {
        IsWaiting = false;
        _isLeaving = true;
        MoveTo(Place + Vector2.Down * HiddenOffset, Colors.Transparent, Tween.EaseType.In).TweenCallback(Callable.From(Disappear));
    }

    // Avisa a saída e remove o cliente
    private void Disappear()
    {
        EmitSignal(SignalName.Left);
        QueueFree();
    }

    // Anima a posição e a transparência ao mesmo tempo, e devolve a animação para encadear o próximo passo
    private Tween MoveTo(Vector2 position, Color color, Tween.EaseType ease)
    {
        _movement?.Kill();
        _movement = CreateTween().SetTrans(Tween.TransitionType.Quad).SetEase(ease);
        _movement.TweenProperty(this, "position", position, MoveDuration);
        _movement.Parallel().TweenProperty(this, "modulate", color, MoveDuration);
        return _movement;
    }
}
