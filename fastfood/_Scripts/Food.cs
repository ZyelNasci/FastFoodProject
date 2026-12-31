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

    /// <summary>Quanto da velocidade da mão passa para a comida arremessada com o mouse, de 0 a 1.</summary>
    [Export(PropertyHint.Range, "0,1,0.05")] public float ThrowStrength { get; private set; } = 0.3f;

    /// <summary>Maior velocidade de um arremesso com o mouse, em pixels por segundo.</summary>
    [Export] public float MaxThrowSpeed { get; private set; } = 500f;

    /// <summary>Velocidade da mão, em pixels por segundo, abaixo da qual a comida só cai reto.</summary>
    [Export] public float MinHandSpeed { get; private set; } = 250f;

    // Tempo da mão que conta para a força do arremesso, em segundos
    private const double TrailTime = 0.09;

    // Quanto a velocidade do arremesso vira inclinação
    private const float LeanPerThrowSpeed = 0.0006f;

    // Distância entre as duas comidas de uma bandeja, em pixels
    private const float TraySpacing = 36f;

    // Volume do que o Atendente faz, mais baixo, porque acontece sem parar
    private const float QuietVolume = -12f;

    // A mãozinha mostra que dá para pegar
    public override Input.CursorShape CursorShape => Input.CursorShape.PointingHand;

    // Diz se ela não está na mão do jogador nem sendo levada pelo Atendente
    public bool IsFree => !IsDragging && !IsCarried;

    // Diz se está na mão de um Atendente
    public bool IsCarried { get; private set; }

    // Diz se ela está parada em algum lugar, sem ninguém segurando
    public bool IsResting => IsFree && !_fall.IsFalling;

    // Diz se ela foi arremessada e ainda não parou
    public bool IsFlying => _fall.IsFlying;

    // Diz se a mão de um Atendente já está vindo buscar ela. Com várias mãos, só uma vai
    public bool IsReserved { get; set; }

    // Onde ela está na horizontal ou, no meio de um arremesso, onde vai cair
    public float LandingX => _fall.TargetX ?? GlobalPosition.X;

    // Clientes de todas as barracas
    private IEnumerable<Customer> AllCustomers => GetStores().SelectMany(store => store.Customers);

    // Diz se foi o jogador que entregou, e não o Atendente
    public bool IsHandDelivered { get; private set; }

    private CollisionShape2D _collision;
    private FallBehaviour _fall;
    private Vector2 _baseScale;
    private Tween _carryTween;

    // Caminho de quando está na mão do Atendente: recebe o progresso, de 0 a 1, e devolve a posição na barraca
    private System.Func<float, Vector2> _carryPath;
    private bool _isDelivered;
    private Sprite2D _shadow;

    // Por onde a mão do jogador passou há pouco, com a hora de cada ponto, em segundos. Dá a força do arremesso
    private readonly Queue<(double Time, Vector2 Position)> _trail = new();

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
        _fall.Bounced += ShowLanding;
    }

    // Cresce na mão e com o mouse em cima, e estica enquanto cai
    public override void _Process(double delta)
    {
        base._Process(delta);
        if (IsDragging)
        {
            RecordTrail();
            Juice.HoldScale(Vector2.One * 1.15f);
            Customer near = FindCustomer();
            foreach (Customer customer in AllCustomers)
                customer.ReactToNear(Data, customer == near);
            return;
        }

        // No ar, inclina para o lado em que vai
        if (IsFlying)
            Juice.HoldRotation(Mathf.Clamp(_fall.SideSpeed * LeanPerThrowSpeed, -MaxLean, MaxLean));

        float stretch = Mathf.Min(Mathf.Abs(_fall.Speed) / 3000f, 0.2f);
        Juice.HoldScale(new Vector2(1f - stretch, 1f + stretch) * (IsHovered && !_isDelivered ? 1.1f : 1f));
    }

    // Balança quando o mouse passa por cima. Na mão do Atendente não, porque é ela que passa pelo mouse, o tempo todo
    public override void SetHovered(bool hovered)
    {
        base.SetHovered(hovered);
        if (!hovered || !IsFree || _isDelivered) return;

        SoundManager.Play(Sfx.Hover, volumeDb: -8f);
        Juice.Twist(0.12f);
    }

    // Aparece crescendo no balcão, depois do delay, em segundos
    public void Appear(float delay)
    {
        Juice.Pivot = Foot;
        Juice.PopIn(delay);
    }

    // Tira a comida da barraca ao pegar, para ela não andar junto quando a barraca for movida. Também tira da mão do Atendente
    public override void StartDragging()
    {
        if (IsCarried)
        {
            _carryTween.Kill();
            SetCarried(false);
        }

        AttachTo(GetTree().CurrentScene);
        base.StartDragging();
        _trail.Clear();

        SoundManager.Play(Sfx.Grab);
        Juice.Pivot = null;
        Juice.Squash(-0.25f);
        ShowShadow(true);
        foreach (Customer customer in AllCustomers)
            customer.Anticipate(Data);
    }

    // Ao soltar na cabeça de um cliente que pediu esta comida, entrega. Senão, ela sai voando com o embalo da mão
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
        {
            SoundManager.Play(Sfx.Drop);
            _fall.Throw(GetThrowVelocity());
        }
    }

    // Guarda onde a mão está e esquece os pontos antigos
    private void RecordTrail()
    {
        double now = Time.GetTicksUsec() / 1000000.0;
        _trail.Enqueue((now, GlobalPosition));
        while (_trail.Count > 2 && now - _trail.Peek().Time > TrailTime)
            _trail.Dequeue();
    }

    // Velocidade do arremesso, em pixels por segundo: uma parte da velocidade da mão no fim do arrasto. Com a mão parada ou lenta, é zero
    private Vector2 GetThrowVelocity()
    {
        RecordTrail();
        var (startTime, start) = _trail.Peek();
        double elapsed = _trail.Last().Time - startTime;
        if (elapsed < 0.01) return Vector2.Zero;

        Vector2 hand = (GlobalPosition - start) / (float)elapsed;
        return hand.Length() < MinHandSpeed ? Vector2.Zero : (hand * ThrowStrength).LimitLength(MaxThrowSpeed);
    }

    // Arremessa a comida num arco até uma posição horizontal da tela. Ela passa na frente das janelas e para no fim da tela
    public void Fling(float targetX)
    {
        AttachTo(GetTree().CurrentScene);
        MoveToFront();
        SoundManager.Play(Sfx.Drop, (float)GD.RandRange(0.8, 1.2), -6f);
        Juice.Pivot = null;
        Juice.Squash(-0.3f);
        _fall.ThrowTo(targetX, (float)GD.RandRange(450.0, 720.0));
    }

    // Sai da barraca e para no lugar, sem cair nem ser pega, para o portal puxar
    public void Freeze()
    {
        AttachTo(GetTree().CurrentScene);
        ProcessMode = ProcessModeEnum.Disabled;
    }

    // Leva a comida sozinha até a cabeça do cliente e entrega. No caminho, o jogador ainda pode pegar
    public void CarryTo(Customer customer, float duration)
    {
        MoveCarried(CreateArc(customer.HeadPosition), duration, () => FinishCarrying(customer));
    }

    // Vai na mesma bandeja de outra comida, que já está a caminho: pula para o lado dela e, no fim, vai até o seu cliente
    public void CarryBeside(Food leader, Customer customer, float duration)
    {
        AttachTo(Store.FoodContainer);
        System.Func<float, Vector2> leaderPath = leader._carryPath;
        Vector2 start = Position;
        Vector2 end = customer.HeadPosition;
        var side = new Vector2(start.X < leader.Position.X ? -TraySpacing : TraySpacing, 0f);
        MoveCarried(progress =>
        {
            Vector2 beside = leaderPath(progress) + side;
            return progress < 0.5f
                ? start.Lerp(beside, Mathf.SmoothStep(0f, 0.5f, progress))
                : beside.Lerp(end, Mathf.SmoothStep(0.5f, 1f, progress));
        }, duration, () => FinishCarrying(customer));
    }

    // Leva a comida sozinha de volta para o lugar dela no balcão
    public void CarryHome(Vector2 slot, float duration)
    {
        MoveCarried(CreateArc(slot), duration, () =>
        {
            SetCarried(false);
            _fall.StartFalling();
        });
    }

    // Cria um caminho em arco de onde ela está até uma posição da barraca dela
    private System.Func<float, Vector2> CreateArc(Vector2 end)
    {
        AttachTo(Store.FoodContainer);
        Vector2 start = Position;
        return progress => start.Lerp(end, progress) + Vector2.Up * Mathf.Sin(progress * Mathf.Pi) * CarryHeight;
    }

    // Move a comida por um caminho, na mão do Atendente
    private void MoveCarried(System.Func<float, Vector2> path, float duration, System.Action finished)
    {
        SetCarried(true);
        Scale = _baseScale;
        SoundManager.Play(Sfx.Grab, volumeDb: QuietVolume);
        Juice.Squash(-0.2f);
        Juice.Twist(0.2f);

        _carryPath = path;
        _carryTween = CreateTween().SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.InOut);
        _carryTween.TweenMethod(Callable.From<float>(progress => Position = path(progress)), 0f, 1f, duration);
        _carryTween.TweenCallback(Callable.From(finished));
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

    // Marca se está na mão do Atendente. Nela, a comida não cai
    private void SetCarried(bool carried)
    {
        IsCarried = carried;

        // Trazida de fora da janela, ela passa na frente das outras barracas
        ZIndex = carried && Store.IsOutside(this) ? AttendantHand.FrontZIndex - 1 : 0;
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
        Juice.HoldRotation(0f);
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
