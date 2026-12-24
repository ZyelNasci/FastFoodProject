using Godot;
using System.Collections.Generic;
using System.Linq;

// Traz um cliente por vez para a barraca. O próximo só começa a ser contado quando o atual vai embora
public partial class CustomerSpawner : Node2D
{
    // Avisa que um pedido acabou
    [Signal] public delegate void OrderFinishedEventHandler();

    /// <summary>Cena usada para criar cada cliente.</summary>
    [Export] public PackedScene CustomerScene { get; private set; }

    // Cliente com um pedido em andamento, ou nulo
    public Customer CurrentCustomer { get; private set; }

    // Multiplica o tempo de espera pelo próximo cliente: 0,5 é a metade
    public float DelayMultiplier { get; set; } = 1f;

    // Volume dos sons dos clientes, em decibéis
    public float SoundVolume { get; set; }

    // Diz se há um pedido em andamento
    public bool HasOpenOrder => CurrentCustomer != null;

    private IReadOnlyCollection<FoodData> _menu;
    private StoreSettings _settings;

    // Abre a barraca: guarda a lista do que pode ser pedido, que pode mudar depois, e começa a contar o primeiro cliente
    public void Open(IReadOnlyCollection<FoodData> menu, StoreSettings settings)
    {
        _menu = menu;
        _settings = settings;

        WaitForNextCustomer();
    }

    // Espera um tempo sorteado e chama o próximo cliente
    private void WaitForNextCustomer()
    {
        double delay = GD.RandRange((double)_settings.MinCustomerDelay, _settings.MaxCustomerDelay);
        Tween tween = CreateTween();
        tween.TweenInterval(delay * DelayMultiplier);
        tween.TweenCallback(Callable.From(SpawnCustomer));
    }

    // Cria um cliente com um pedido sorteado
    private void SpawnCustomer()
    {
        var customer = CustomerScene.Instantiate<Customer>();
        customer.SoundVolume = SoundVolume;
        customer.OrderCompleted += OnOrderCompleted;
        customer.Left += WaitForNextCustomer;
        AddChild(customer);
        CurrentCustomer = customer;
        customer.Arrive(CreateOrder());
    }

    // Encerra o pedido e avisa
    private void OnOrderCompleted()
    {
        CurrentCustomer = null;
        EmitSignal(SignalName.OrderFinished);
    }

    // Sorteia quantos e quais produtos entram no pedido, sem repetir
    private IEnumerable<FoodData> CreateOrder()
    {
        int size = GD.RandRange(1, Mathf.Min(_settings.MaxOrderSize, _menu.Count));
        return _menu.OrderBy(_ => GD.Randi()).Take(size);
    }
}
