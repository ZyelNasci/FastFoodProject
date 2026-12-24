using Godot;
using System.Linq;

// Atendente da barraca. Depois de comprado, leva sozinho um produto por vez até o cliente
public partial class Attendant : Node
{
    /// <summary>Tempo, em segundos, entre uma entrega e outra.</summary>
    [Export(PropertyHint.Range, "0.1,30,0.1,or_greater")] public float Interval { get; private set; } = 2.5f;

    private FoodStore _store;
    private double _elapsed;

    // Guarda a barraca onde ele trabalha
    public override void _Ready()
    {
        _store = GetParent<FoodStore>();
    }

    // Conta o tempo enquanto há um cliente esperando, e entrega
    public override void _Process(double delta)
    {
        Customer customer = _store.CurrentCustomer;
        if (customer == null || !customer.IsWaiting || _store.Upgrades.GetBonus(UpgradeType.Attendant) <= 0f)
        {
            _elapsed = 0;
            return;
        }

        _elapsed += delta;
        if (_elapsed < Interval) return;

        // O que está na mão do jogador fica com ele
        Food food = _store.CounterFoods.FirstOrDefault(food => food.IsFree && customer.Wants(food.Data));
        if (food == null) return;

        _elapsed = 0;
        food.CarryTo(customer);
    }
}
