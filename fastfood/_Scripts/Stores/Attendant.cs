using Godot;
using System.Collections.Generic;
using System.Linq;

// Atendente da barraca. Depois de comprado, leva sozinho um produto por vez até os clientes, com a mão, e às vezes dois, com a Bandeja dupla.
// Com a vantagem permanente Duas mãos, a barraca tem dois deles.
// No evento Três braços, toda barraca ganha mais dois iguais, e quem não faz falta na própria barraca ajuda as outras
public partial class Attendant : Node
{
    /// <summary>Tempo, em segundos, entre uma entrega e outra, no primeiro nível.</summary>
    [Export(PropertyHint.Range, "0.1,30,0.1,or_greater")] public float Interval { get; private set; } = 2.5f;

    /// <summary>Mão que ele usa.</summary>
    [Export] public NodePath HandPath { get; private set; } = "../AttendantArea/Hand";

    /// <summary>Ligado, este é um dos braços a mais, que só existem durante o evento Três braços.</summary>
    [Export] public bool IsExtra { get; private set; }

    /// <summary>Ligado, esta é a segunda mão, que só existe com a vantagem permanente Duas mãos.</summary>
    [Export] public bool IsSecondHand { get; private set; }

    // Tempo que o braço de outra barraca leva para chegar, mais ou menos, em segundos
    private const double HelpTime = 1.5;

    private FoodStore _store;
    private GameEventManager _events;
    private PrestigeManager _prestige;
    private AttendantHand _hand;
    private Food _food;
    private Customer _customer;

    // Tempo desde a última entrega na própria barraca, e desde a última em qualquer uma. Ajudar outra não atrasa a própria
    private double _elapsed;
    private double _elapsedAny;
    private bool _isHelping;

    // Tempo entre as entregas, já com os níveis: com o dobro da velocidade, é a metade
    private double CurrentInterval => Interval / Speed;

    // Velocidade de entrega. No primeiro nível, sem a vantagem permanente, é 1
    private float Speed => (1f + _store.Upgrades.GetBonusAfterFirst(UpgradeType.Attendant)) * (1f + _prestige.GetBonus(PerkType.AttendantSpeed));

    // Guarda a barraca onde ele trabalha e a mão dele
    public override void _Ready()
    {
        _store = GetParent<FoodStore>();
        _hand = GetNode<AttendantHand>(HandPath);
        _events = GameEventManager.Find(GetTree());
        _prestige = GetNode<PrestigeManager>("/root/PrestigeManager");
    }

    // Larga tudo e não trabalha mais. Os braços a mais somem
    public void StopWorking()
    {
        ProcessMode = ProcessModeEnum.Disabled;
        _hand.Rest();
        if (IsExtra || IsSecondHand)
            _hand.Hide();
    }

    // Diz se é hora do evento Três braços
    private bool IsThreeArms => _events?.IsActive(GameEvent.ThreeArms) == true;

    // Diz se os Atendentes têm a segunda mão
    private bool HasSecondHand => _prestige.GetBonus(PerkType.SecondHand) > 0f;

    // Diz se ele está trabalhando: sempre depois de comprado e, no Três braços, em toda barraca. A segunda mão também precisa da vantagem dela
    private bool IsWorking => (!IsSecondHand || HasSecondHand) && (IsThreeArms || !IsExtra && _store.Upgrades.GetBonus(UpgradeType.Attendant) > 0f);

    // Diz se ele está fora, ajudando outra barraca
    private bool IsAway => _isHelping && (_food != null || _hand.IsCarrying);

    // Diz se ele já está servindo a própria barraca ou vai poder começar antes de alguém de fora chegar
    private bool IsServingHome => IsWorking && !IsAway && (_food != null || _hand.IsCarrying || _elapsed >= CurrentInterval - HelpTime);

    // Diz se já é quase hora da próxima entrega. A mão sai um pouco antes
    private bool IsReady => _elapsed >= CurrentInterval - _hand.CurrentReachDuration;

    // Diz se os outros braços da própria barraca não bastam para o que os clientes dela esperam
    private bool IsNeededAtHome => CountPending(_store) > GetAttendants(_store).Count(other => other != this && other.IsWorking && !other.IsAway);

    // Barracas que ele pode ajudar no Três braços, da mais perto para a mais longe: as que têm mais pedidos que braços prontos
    private IEnumerable<FoodStore> GetStoresToHelp()
    {
        return GetTree().GetNodesInGroup(FoodStore.GroupName).OfType<FoodStore>()
            .Where(store => store != _store && CountPending(store) > GetAttendants(store).Count(other => other.IsServingHome))
            .OrderBy(store => store.GlobalPosition.DistanceSquaredTo(_store.GlobalPosition));
    }

    // Quantos produtos os clientes de uma barraca ainda esperam
    private static int CountPending(FoodStore store)
    {
        return store.Customers.Where(customer => customer.IsWaiting).Sum(customer => customer.PendingCount);
    }

    // Os braços de uma barraca
    private static IEnumerable<Attendant> GetAttendants(FoodStore store)
    {
        return store.GetChildren().OfType<Attendant>();
    }

    // Diz se há alguém esperando nas barracas que ele atende
    private bool HasWork()
    {
        IEnumerable<FoodStore> stores = IsThreeArms ? GetTree().GetNodesInGroup(FoodStore.GroupName).OfType<FoodStore>() : new[] { _store };
        return stores.Any(store => store.Customers.Any(customer => customer.IsWaiting));
    }

    // Busca a comida que caiu fora da janela e, com um cliente esperando, entrega um produto de tempo em tempo
    public override void _Process(double delta)
    {
        // Quem está levando uma comida termina antes de sumir
        bool wasVisible = _hand.Visible;
        _hand.IsCrowded = IsExtra && HasSecondHand;
        _hand.Visible = IsWorking || _hand.IsCarrying;
        if (wasVisible != _hand.Visible && IsThreeArms)
            PixelBurst.Play(_store, BurstType.Sparkles, _hand.RestPosition);

        if (!IsWorking)
        {
            CancelReach();
            return;
        }

        // A mão acelera menos que as entregas, para continuar dando para ver, e mesmo assim chega a tempo
        _hand.Speed = Mathf.Sqrt(Speed);
        bool hasWork = HasWork();
        _elapsed = hasWork ? _elapsed + delta : 0;
        _elapsedAny = hasWork ? _elapsedAny + delta : 0;
        if (_hand.IsCarrying) return;

        // No Botão de dinheiro, larga o serviço e vai apertar
        if (_events?.Button != null)
        {
            CancelReach();
            _hand.Press(_events.Button);
            return;
        }

        if (_food == null)
            ChooseNext();
        else if (!CanContinue())
            CancelReach();
        else if (_hand.HasArrived)
            Grab();
    }

    // Decide o que buscar: primeiro o que está caído fora da janela, depois a próxima entrega, um pouco antes da hora
    private void ChooseNext()
    {
        Food fallen = _store.CounterFoods.FirstOrDefault(food => food.IsResting && !food.IsReserved && _store.IsOutside(food));
        if (fallen != null)
            ReachFor(fallen, null);
        else if (IsReady && !TryDeliver(_store))
            TryHelp();
    }

    // No Três braços, sem fazer falta na própria barraca, procura algo para levar nas outras
    private void TryHelp()
    {
        if (!IsThreeArms || IsNeededAtHome || _elapsedAny < CurrentInterval - _hand.CurrentReachDuration) return;

        foreach (FoodStore store in GetStoresToHelp())
        {
            if (TryDeliver(store)) return;
        }
    }

    // Procura algo para levar numa barraca, e devolve falso se não há. Atende primeiro quem chegou antes, e o que está na mão do jogador fica com ele
    private bool TryDeliver(FoodStore store)
    {
        foreach (Customer customer in store.Customers)
        {
            Food food = FindFood(store, customer);
            if (food == null) continue;

            ReachFor(food, customer);
            return true;
        }

        return false;
    }

    // Manda a mão até uma comida. Sem cliente, é uma que caiu fora da janela
    private void ReachFor(Food food, Customer customer)
    {
        _food = food;
        _food.IsReserved = true;
        _customer = customer;
        _isHelping = food.Store != _store;
        _hand.ReachFor(food);
    }

    // Diz se ainda vale ir até a comida escolhida. O jogador pode ter pegado ela enquanto a mão estava no caminho,
    // e quem ia ajudar outra barraca volta se a própria precisar dele
    private bool CanContinue()
    {
        if (_isHelping && IsNeededAtHome) return false;
        if (!IsInstanceValid(_food) || !_food.Store.CounterFoods.Contains(_food) || !_food.IsFree || _food.IsFlying) return false;
        return _customer == null || !_food.Store.IsOutside(_food) && IsInstanceValid(_customer) && _customer.Wants(_food.Data);
    }

    // Pega a comida e leva até o cliente. A que estava caída só vai direto para um cliente se já for hora de entregar, senão volta para o balcão
    private void Grab()
    {
        bool isFallen = _customer == null;
        if (isFallen && _elapsed >= CurrentInterval)
            _customer = _store.Customers.FirstOrDefault(customer => customer.Wants(_food.Data));

        Vector2 slot = _store.GetSlotPosition(_food.Data.Category);
        Vector2 end = _customer?.HeadPosition ?? slot;
        float duration = _food.CarryDuration / _hand.Speed;
        if (isFallen)
            duration = _hand.GetStretchDuration(_store.ToLocal(_food.GlobalPosition), end, duration * 2f);

        if (_customer == null)
            _food.CarryHome(slot, duration);
        else
        {
            _elapsedAny = 0;
            if (!_isHelping)
                _elapsed = 0;

            _food.CarryTo(_customer, duration);
        }

        _hand.Carry(isFallen || _isHelping ? null : TryCarrySecond(duration));
        _food.IsReserved = false;
        _food = null;
        _customer = null;
    }

    // Sorteia se ele leva mais uma comida na mesma viagem, com a Bandeja dupla. Prefere outra do mesmo cliente. Devolve a que foi junto, ou nulo
    private Food TryCarrySecond(float duration)
    {
        if (GD.Randf() >= _store.Upgrades.GetBonus(UpgradeType.DoubleTray)) return null;

        foreach (Customer customer in _store.Customers.OrderByDescending(customer => customer == _customer))
        {
            Food second = FindFood(_store, customer);
            if (second == null) continue;

            second.CarryBeside(_food, customer, duration);
            return second;
        }

        return null;
    }

    // Procura no balcão uma comida livre que o cliente ainda espera, ou nulo
    private static Food FindFood(FoodStore store, Customer customer)
    {
        return store.CounterFoods.FirstOrDefault(food => food.IsFree && !food.IsReserved && !food.IsFlying && !store.IsOutside(food) && customer.Wants(food.Data));
    }

    // Desiste de buscar a comida
    private void CancelReach()
    {
        if (_food == null) return;

        if (IsInstanceValid(_food))
            _food.IsReserved = false;

        _food = null;
        _customer = null;
        _hand.Rest();
    }
}
