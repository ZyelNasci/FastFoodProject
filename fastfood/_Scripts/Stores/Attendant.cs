using Godot;
using System.Linq;

// Atendente da barraca. Depois de comprado, leva sozinho um produto por vez até os clientes, com a mão
public partial class Attendant : Node
{
    /// <summary>Tempo, em segundos, entre uma entrega e outra, no primeiro nível.</summary>
    [Export(PropertyHint.Range, "0.1,30,0.1,or_greater")] public float Interval { get; private set; } = 2.5f;

    private FoodStore _store;
    private AttendantHand _hand;
    private Food _food;
    private Customer _customer;
    private double _elapsed;

    // Tempo entre as entregas, já com os níveis: com o dobro da velocidade, é a metade
    private double CurrentInterval => Interval / Speed;

    // Velocidade de entrega. No primeiro nível é 1
    private float Speed => 1f + _store.Upgrades.GetBonusAfterFirst(UpgradeType.Attendant);

    // Guarda a barraca onde ele trabalha e a mão dele
    public override void _Ready()
    {
        _store = GetParent<FoodStore>();
        _hand = GetNode<AttendantHand>("../AttendantArea/Hand");
    }

    // Busca a comida que caiu fora da janela e, com um cliente esperando, entrega um produto de tempo em tempo
    public override void _Process(double delta)
    {
        _hand.Visible = _store.Upgrades.GetBonus(UpgradeType.Attendant) > 0f;
        if (!_hand.Visible)
        {
            CancelReach();
            return;
        }

        // A mão acelera menos que as entregas, para continuar dando para ver, e mesmo assim chega a tempo
        _hand.Speed = Mathf.Sqrt(Speed);
        _elapsed = _store.Customers.Any(customer => customer.IsWaiting) ? _elapsed + delta : 0;
        if (_hand.IsCarrying) return;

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
        Food fallen = _store.CounterFoods.FirstOrDefault(food => food.IsResting && _store.IsOutside(food));
        if (fallen != null)
            ReachFor(fallen, null);
        else if (_elapsed >= CurrentInterval - _hand.CurrentReachDuration)
            ChooseDelivery();
    }

    // Escolhe o que levar. Atende primeiro quem chegou antes, e o que está na mão do jogador fica com ele
    private void ChooseDelivery()
    {
        foreach (Customer customer in _store.Customers)
        {
            Food food = _store.CounterFoods.FirstOrDefault(food => food.IsFree && !food.IsFlying && !_store.IsOutside(food) && customer.Wants(food.Data));
            if (food == null) continue;

            ReachFor(food, customer);
            return;
        }
    }

    // Manda a mão até uma comida. Sem cliente, é uma que caiu fora da janela
    private void ReachFor(Food food, Customer customer)
    {
        _food = food;
        _customer = customer;
        _hand.ReachFor(food);
    }

    // Diz se ainda vale ir até a comida escolhida. O jogador pode ter pegado ela enquanto a mão estava no caminho
    private bool CanContinue()
    {
        if (!IsInstanceValid(_food) || !_store.CounterFoods.Contains(_food) || !_food.IsFree || _food.IsFlying) return false;
        return _customer == null || !_store.IsOutside(_food) && IsInstanceValid(_customer) && _customer.Wants(_food.Data);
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
            _elapsed = 0;
            _food.CarryTo(_customer, duration);
        }

        _hand.Carry();
        _food = null;
        _customer = null;
    }

    // Desiste de buscar a comida
    private void CancelReach()
    {
        if (_food == null) return;

        _food = null;
        _customer = null;
        _hand.Rest();
    }
}
