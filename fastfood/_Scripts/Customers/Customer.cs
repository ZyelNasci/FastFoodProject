using Godot;
using System.Collections.Generic;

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

    // Diz se ele já fez o pedido e está esperando
    public bool IsWaiting { get; private set; }

    private readonly List<FoodData> _pending = new();
    private SpeechBubble _bubble;
    private int _itemsFalling;

    // Começa com o balão escondido
    public override void _Ready()
    {
        _bubble = GetNode<SpeechBubble>("SpeechBubble");
        _bubble.Hide();
    }

    // Recebe o pedido, sobe de trás do balcão e mostra o balão
    public void Arrive(IEnumerable<FoodData> order)
    {
        _pending.AddRange(order);

        Position = Vector2.Down * HiddenOffset;
        Modulate = Colors.Transparent;
        MoveTo(Vector2.Zero, Colors.White, Tween.EaseType.Out).TweenCallback(Callable.From(StartWaiting));
    }

    // Centro da cabeça, na posição dentro da barraca
    public Vector2 HeadPosition => Position + GetNode<Node2D>("HeadShape").Position;

    // Diz se este produto ainda falta no pedido
    public bool Wants(FoodData item)
    {
        return IsWaiting && _pending.Contains(item);
    }

    // Tenta entregar um produto. Devolve falso se ele não faz parte do que falta no pedido
    public bool TryReceive(FoodData item)
    {
        if (!IsWaiting || !_pending.Remove(item)) return false;

        _itemsFalling++;
        _bubble.ShowItems(_pending);

        return true;
    }

    // Um produto entregue sumiu atrás do balcão. Quando some o último, o cliente vai embora
    public void FinishItem()
    {
        _itemsFalling--;
        if (_pending.Count == 0 && _itemsFalling == 0)
            Leave();
    }

    // Mostra o pedido e passa a aceitar entregas
    private void StartWaiting()
    {
        IsWaiting = true;
        _bubble.ShowItems(_pending);
    }

    // Encerra o pedido, desce para trás do balcão e some
    private void Leave()
    {
        IsWaiting = false;
        EmitSignal(SignalName.OrderCompleted);
        MoveTo(Vector2.Down * HiddenOffset, Colors.Transparent, Tween.EaseType.In).TweenCallback(Callable.From(Disappear));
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
        Tween tween = CreateTween().SetTrans(Tween.TransitionType.Quad).SetEase(ease);
        tween.TweenProperty(this, "position", position, MoveDuration);
        tween.Parallel().TweenProperty(this, "modulate", color, MoveDuration);
        return tween;
    }
}
