using Godot;
using System.Collections.Generic;
using System.Linq;

// Uma comida na tela. A aparência e o tamanho vêm do FoodData
public partial class Food : Draggable
{
    // Avisa que a comida foi entregue a um cliente
    [Signal] public delegate void DeliveredEventHandler(Customer customer);

    // Avisa que a comida entregue sumiu atrás do balcão
    [Signal] public delegate void VanishedEventHandler();

    /// <summary>Qual comida é esta. Quando ela sai de uma barraca, é a barraca que preenche.</summary>
    [Export] public FoodData Data { get; set; }

    // Barraca dona desta comida. Na mão do jogador, ela também serve para os clientes das outras
    public FoodStore Store { get; set; }

    /// <summary>Duração do caminho até o cliente quando o Atendente leva, em segundos.</summary>
    [Export] public float CarryDuration { get; private set; } = 0.6f;

    /// <summary>Altura do arco que ela faz quando o Atendente leva, em pixels.</summary>
    [Export] public float CarryHeight { get; private set; } = 14f;

    // Velocidade de queda em que o pouso tem o efeito mais forte, e abaixo da qual não tem nenhum
    private const float HardLandingSpeed = 700f;
    private const float SoftLandingSpeed = 50f;

    // Volume do que o Atendente faz, mais baixo, porque acontece sem parar
    private const float QuietVolume = -12f;

    // A mãozinha mostra que dá para pegar
    public override Input.CursorShape CursorShape => Input.CursorShape.PointingHand;

    // Diz se ela não está na mão do jogador nem sendo levada pelo Atendente
    public bool IsFree => !IsDragging && !_isCarried;

    // Diz se ela está parada em algum lugar, sem ninguém segurando
    public bool IsResting => IsFree && !_fall.IsFalling;

    // Diz se ela foi arremessada e ainda não chegou no fim da tela
    public bool IsFlying => _fall.IsFlying;

    // Diz se a mão de um Atendente já está vindo buscar ela. Com várias mãos, só uma vai
    public bool IsReserved { get; set; }

    // Onde ela está na horizontal ou, no meio de um arremesso, onde vai cair
    public float LandingX => IsFlying ? _landingX : GlobalPosition.X;

    // Clientes de todas as barracas
    private IEnumerable<Customer> AllCustomers => GetStores().SelectMany(store => store.Customers);

    // Diz se foi o jogador que entregou, e não o Atendente
    public bool IsHandDelivered { get; private set; }

    private CollisionShape2D _collision;
    private FallBehaviour _fall;
    private Vector2 _baseScale;
    private bool _isCarried;
    private bool _isDelivered;
    private float _landingX;
    private Sprite2D _shadow;

    // Base da imagem, que fica parada quando a comida amassa
    private Vector2 Foot => new(0f, Data.Texture.GetHeight() / 2f);

    // Monta a comida e passa a acompanhar onde ela pousa
    public override void _Ready()
    {
        base._Ready();
        _collision = GetNode<CollisionShape2D>("CollisionShape2D");
        _fall = GetNode<FallBehaviour>("FallBehaviour");
        _baseScale = Scale;
        _shadow = GetNode<Sprite2D>("Sprite2D/Shadow");
        ApplyData();
        _fall.Landed += OnLanded;
    }

    // Cresce na mão e com o mouse em cima, e estica enquanto cai
    public override void _Process(double delta)
    {
        base._Process(delta);
        if (IsDragging)
        {
            Juice.HoldScale(Vector2.One * 1.15f);
            Customer near = FindCustomer();
            foreach (Customer customer in AllCustomers)
                customer.ReactToNear(Data, customer == near);
            return;
        }

        float stretch = Mathf.Min(Mathf.Abs(_fall.Speed) / 3000f, 0.2f);
        Juice.HoldScale(new Vector2(1f - stretch, 1f + stretch) * (IsHovered && IsFree && !_isDelivered ? 1.1f : 1f));
    }

    // Balança quando o mouse passa por cima
    public override void SetHovered(bool hovered)
    {
        base.SetHovered(hovered);
        if (!hovered || IsDragging || _isDelivered) return;

        SoundManager.Play(Sfx.Hover, volumeDb: -8f);
        Juice.Twist(0.12f);
    }

    // Aparece crescendo no balcão, depois do delay, em segundos
    public void Appear(float delay)
    {
        Juice.Pivot = Foot;
        Juice.PopIn(delay);
    }

    // Tira a comida da barraca ao pegar, para ela não andar junto quando a barraca for movida
    public override void StartDragging()
    {
        AttachTo(GetTree().CurrentScene);
        base.StartDragging();

        SoundManager.Play(Sfx.Grab);
        Juice.Pivot = null;
        Juice.Squash(-0.25f);
        ShowShadow(true);
        foreach (Customer customer in AllCustomers)
            customer.Anticipate(Data);
    }

    // Ao soltar na cabeça de um cliente que pediu esta comida, entrega. Senão, ela cai
    public override void StopDragging()
    {
        Customer customer = FindCustomer();
        base.StopDragging();
        ShowShadow(false);
        foreach (Customer other in AllCustomers)
            other.CalmDown();

        if (customer != null && customer.TryReceive(Data, 0f))
        {
            IsHandDelivered = true;
            EmitSignal(SignalName.Delivered, customer);
        }
        else
            SoundManager.Play(Sfx.Drop);
    }

    // Arremessa a comida num arco até uma posição horizontal da tela. Ela passa na frente das janelas e cai no fim da tela
    public void Fling(float targetX)
    {
        const float duration = 0.7f;

        _landingX = targetX;
        AttachTo(GetTree().CurrentScene);
        MoveToFront();
        SoundManager.Play(Sfx.Drop, (float)GD.RandRange(0.8, 1.2), -6f);
        Juice.Pivot = null;
        Juice.Squash(-0.3f);
        Juice.Twist(targetX < GlobalPosition.X ? -1.2f : 1.2f);
        _fall.Launch(new Vector2((targetX - GlobalPosition.X) / duration, (float)GD.RandRange(-380.0, -260.0)), duration);
    }

    // Leva a comida sozinha até a cabeça do cliente e entrega. No caminho, o jogador não consegue pegar
    public void CarryTo(Customer customer, float duration)
    {
        MoveCarried(customer.HeadPosition, duration, () => FinishCarrying(customer));
    }

    // Leva a comida sozinha de volta para o lugar dela no balcão
    public void CarryHome(Vector2 slot, float duration)
    {
        MoveCarried(slot, duration, () =>
        {
            SetCarried(false);
            _fall.StartFalling();
        });
    }

    // Move a comida num arco, na mão do Atendente, até uma posição da barraca dela
    private void MoveCarried(Vector2 end, float duration, System.Action finished)
    {
        SetCarried(true);
        AttachTo(Store.FoodContainer);
        Scale = _baseScale;
        SoundManager.Play(Sfx.Grab, volumeDb: QuietVolume);
        Juice.Squash(-0.2f);
        Juice.Twist(0.2f);

        Vector2 start = Position;
        Tween tween = CreateTween().SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.InOut);
        tween.TweenMethod(Callable.From<float>(progress =>
            Position = start.Lerp(end, progress) + Vector2.Up * Mathf.Sin(progress * Mathf.Pi) * CarryHeight), 0f, 1f, duration);
        tween.TweenCallback(Callable.From(finished));
    }

    // Cai por trás do balcão e some. O layer é onde ela passa a ser desenhada, e o hiddenY é a altura em que o balcão a esconde
    public void FallBehind(Node2D layer, float hiddenY)
    {
        CollisionLayer = 0;
        _isDelivered = true;
        Juice.Pivot = null;
        Juice.Squash(0.3f);
        Juice.Twist(GD.Randf() < 0.5f ? -0.6f : 0.6f);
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
        if (IsInstanceValid(customer) && customer.TryReceive(Data, QuietVolume))
            EmitSignal(SignalName.Delivered, customer);
        else
            _fall.StartFalling();
    }

    // Liga ou desliga o clique e a queda enquanto o Atendente leva a comida
    private void SetCarried(bool carried)
    {
        _isCarried = carried;

        // Trazida de fora da janela, ela passa na frente das outras barracas
        ZIndex = carried && Store.IsOutside(this) ? AttendantHand.FrontZIndex - 1 : 0;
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
        _shadow.Texture = Data.Texture;
        _collision.Shape = new RectangleShape2D { Size = Data.Texture.GetSize() };
    }

    // Todas as barracas da cena
    private IEnumerable<FoodStore> GetStores()
    {
        return GetTree().GetNodesInGroup(FoodStore.GroupName).OfType<FoodStore>();
    }

    // Diz se a cabeça de um cliente está escondida atrás de outra barraca
    private bool IsHidden(Customer customer)
    {
        Vector2 head = customer.GetNode<Node2D>("HeadShape").GlobalPosition;
        return GetStores().Any(store => store != customer.Store && store.VisibleRect.HasPoint(head) && store.IsGreaterThan(customer.Store));
    }

    // Procura um cliente, de qualquer barraca, com a cabeça encostada na comida. Entre vários, prefere quem pediu ela, e depois o mais perto
    private Customer FindCustomer()
    {
        // Roda a cada quadro do arrasto, então a consulta é liberada na hora
        using var query = new PhysicsShapeQueryParameters2D
        {
            Shape = _collision.Shape,
            Transform = _collision.GlobalTransform,
            CollisionMask = PhysicsLayers.Customer,
            CollideWithAreas = true,
            CollideWithBodies = false
        };

        var hits = GetWorld2D().DirectSpaceState.IntersectShape(query);
        var found = new List<Customer>();
        foreach (var hit in hits)
        {
            if (hit["collider"].As<GodotObject>() is Customer customer && !IsHidden(customer))
                found.Add(customer);
        }

        return found.OrderByDescending(customer => customer.Wants(Data))
            .ThenBy(customer => customer.GetNode<Node2D>("HeadShape").GlobalPosition.DistanceTo(GlobalPosition)).FirstOrDefault();
    }

    // Ao pousar no balcão de uma barraca, a comida passa a andar junto com ela e fica do tamanho dela
    private void OnLanded(Node2D ground)
    {
        float landingSpeed = _fall.LandingSpeed;
        if (ground?.GetParent() is FoodStore store)
        {
            AttachTo(store.FoodContainer);
            ResizeTo(_baseScale);
        }

        ShowLanding(landingSpeed);
    }

    // Amassa, levanta poeira e faz som, conforme a velocidade da batida
    private void ShowLanding(float speed)
    {
        if (speed < SoftLandingSpeed) return;

        float strength = Mathf.Clamp(speed / HardLandingSpeed, 0.2f, 1f);
        Juice.Pivot = Foot;
        Juice.Squash(0.45f * strength);
        SoundManager.Play(Sfx.Land, 1.3f - 0.4f * strength, Mathf.LinearToDb(strength));

        // Solta na tela, a poeira precisa acompanhar o tamanho da barraca
        float scale = GetParent() == GetTree().CurrentScene ? Scale.X / _baseScale.X : 1f;
        Vector2 foot = Position + Foot * Scale;
        PixelBurst.Play(GetParent(), BurstType.Dust, foot, strength, scale: scale);
        PixelBurst.Play(GetParent(), BurstType.Crumbs, foot, strength * 0.7f, PixelBurst.GetColors(Data.Texture), scale);
    }

    // Mostra a sombra enquanto a comida está na mão, como se ela estivesse no alto
    private void ShowShadow(bool visible)
    {
        _shadow.Visible = visible;
        if (!visible) return;

        _shadow.Position = Vector2.Zero;
        CreateTween().TweenProperty(_shadow, "position", new Vector2(2f, 4f), 0.12f);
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
