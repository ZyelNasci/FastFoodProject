using Godot;

// Uma comida na tela. A aparência e o tamanho vêm do FoodData
public partial class Food : Draggable
{
    // Avisa que a comida foi entregue a um cliente
    [Signal] public delegate void DeliveredEventHandler(Customer customer);

    // Avisa que a comida entregue sumiu atrás do balcão
    [Signal] public delegate void VanishedEventHandler();

    /// <summary>Qual comida é esta. Quando ela sai de uma barraca, é a barraca que preenche.</summary>
    [Export] public FoodData Data { get; set; }

    // Barraca dona desta comida. Só os clientes dela aceitam a entrega
    public FoodStore Store { get; set; }

    /// <summary>Duração do caminho até o cliente quando o Atendente leva, em segundos.</summary>
    [Export] public float CarryDuration { get; private set; } = 0.6f;

    /// <summary>Altura do arco que ela faz quando o Atendente leva, em pixels.</summary>
    [Export] public float CarryHeight { get; private set; } = 14f;

    // Diz se ela não está na mão do jogador nem sendo levada pelo Atendente
    public bool IsFree => !IsDragging && !_isCarried;

    private CollisionShape2D _collision;
    private FallBehaviour _fall;
    private Vector2 _baseScale;
    private bool _isCarried;

    // Monta a comida e passa a acompanhar onde ela pousa
    public override void _Ready()
    {
        base._Ready();
        _collision = GetNode<CollisionShape2D>("CollisionShape2D");
        _fall = GetNode<FallBehaviour>("FallBehaviour");
        _baseScale = Scale;
        ApplyData();
        _fall.Landed += OnLanded;
    }

    // Tira a comida da barraca ao pegar, para ela não andar junto quando a barraca for movida
    public override void StartDragging()
    {
        AttachTo(GetTree().CurrentScene);
        base.StartDragging();
    }

    // Ao soltar na cabeça de um cliente que pediu esta comida, entrega. Senão, ela cai
    public override void StopDragging()
    {
        Customer customer = FindCustomer();
        base.StopDragging();

        if (customer != null && customer.TryReceive(Data))
            EmitSignal(SignalName.Delivered, customer);
    }

    // Leva a comida sozinha até a cabeça do cliente e entrega. No caminho, o jogador não consegue pegar
    public void CarryTo(Customer customer)
    {
        SetCarried(true);
        AttachTo(Store.FoodContainer);
        Scale = _baseScale;

        Vector2 start = Position;
        Vector2 end = customer.HeadPosition;
        Tween tween = CreateTween().SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.InOut);
        tween.TweenMethod(Callable.From<float>(progress =>
            Position = start.Lerp(end, progress) + Vector2.Up * Mathf.Sin(progress * Mathf.Pi) * CarryHeight), 0f, 1f, CarryDuration);
        tween.TweenCallback(Callable.From(() => FinishCarrying(customer)));
    }

    // Cai por trás do balcão e some. O layer é onde ela passa a ser desenhada, e o hiddenY é a altura em que o balcão a esconde
    public void FallBehind(Node2D layer, float hiddenY)
    {
        CollisionLayer = 0;
        _fall.ProcessMode = ProcessModeEnum.Disabled;
        AttachTo(layer);

        float endY = hiddenY + Data.Texture.GetHeight() * Scale.Y * 0.5f;
        float distance = Mathf.Max(endY - Position.Y, 0f);
        float duration = Mathf.Sqrt(2f * distance / _fall.Acceleration);

        // Quad com EaseIn é a mesma curva de uma queda com aceleração constante
        Tween tween = CreateTween().SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In);
        tween.TweenProperty(this, "position:y", endY, duration);
        tween.TweenCallback(Callable.From(Vanish));
    }

    // Entrega no fim do caminho. Se o cliente não quiser mais, ela cai de volta
    private void FinishCarrying(Customer customer)
    {
        SetCarried(false);
        if (customer.TryReceive(Data))
            EmitSignal(SignalName.Delivered, customer);
        else
            _fall.StartFalling();
    }

    // Liga ou desliga o clique e a queda enquanto o Atendente leva a comida
    private void SetCarried(bool carried)
    {
        _isCarried = carried;
        CollisionLayer = carried ? 0 : PhysicsLayers.Draggable;
        _fall.ProcessMode = carried ? ProcessModeEnum.Disabled : ProcessModeEnum.Inherit;
    }

    // Avisa que sumiu e remove a comida
    private void Vanish()
    {
        EmitSignal(SignalName.Vanished);
        QueueFree();
    }

    // Ajusta o tamanho de uma comida solta quando a barraca dela muda de tamanho
    public void MatchWindowScale(Vector2 windowScale)
    {
        if (GetParent() == GetTree().CurrentScene)
            ResizeTo(_baseScale * windowScale);
    }

    // Aplica a imagem e ajusta a colisão ao tamanho dela
    private void ApplyData()
    {
        if (Data?.Texture == null)
        {
            GD.PushError($"A comida '{Name}' está sem FoodData ou sem imagem.");
            return;
        }

        Sprite.Texture = Data.Texture;
        _collision.Shape = new RectangleShape2D { Size = Data.Texture.GetSize() };
    }

    // Procura um cliente da própria barraca com a cabeça encostada na comida
    private Customer FindCustomer()
    {
        var query = new PhysicsShapeQueryParameters2D
        {
            Shape = _collision.Shape,
            Transform = _collision.GlobalTransform,
            CollisionMask = PhysicsLayers.Customer,
            CollideWithAreas = true,
            CollideWithBodies = false
        };

        foreach (var hit in GetWorld2D().DirectSpaceState.IntersectShape(query))
        {
            if (hit["collider"].As<GodotObject>() is Customer customer && Store != null && Store.IsAncestorOf(customer))
                return customer;
        }

        return null;
    }

    // Ao pousar no balcão de uma barraca, a comida passa a andar junto com ela e fica do tamanho dela
    private void OnLanded(Node2D ground)
    {
        if (ground?.GetParent() is not FoodStore store) return;

        AttachTo(store.FoodContainer);
        ResizeTo(_baseScale);
    }

    // Muda o tamanho e deixa a comida cair de novo até o apoio
    private void ResizeTo(Vector2 scale)
    {
        if (Scale.IsEqualApprox(scale)) return;

        Scale = scale;
        _fall.StartFalling();
    }

    // Troca o pai da comida sem tirar ela do lugar
    private void AttachTo(Node newParent)
    {
        if (GetParent() != newParent)
            Reparent(newParent);
    }
}
