using Godot;
using System.Collections.Generic;
using System.Linq;

// Traz os clientes para a barraca, um depois do outro, enquanto houver lugar livre
public partial class CustomerSpawner : Node2D
{
    // Distância entre os lugares dos clientes, em pixels da barraca
    private const float SlotSpacing = 45f;

    // Tempo entre um cliente e outro no evento Rush hour, em segundos, para não chegarem todos no mesmo instante
    private const float RushDelay = 0.15f;

    // Avisa que um pedido acabou
    [Signal] public delegate void OrderFinishedEventHandler();

    /// <summary>Cena usada para criar cada cliente.</summary>
    [Export] public PackedScene CustomerScene { get; private set; }

    // Clientes com um pedido em andamento, do que chegou primeiro ao último
    public IReadOnlyList<Customer> Customers => _customers;

    // Multiplica o tempo de espera pelo próximo cliente: 0,5 é a metade
    public float DelayMultiplier { get; set; } = 1f;

    // Quantas vezes o cliente pode pedir o mesmo produto, no máximo. Com 1, ele nunca repete
    public int MaxRepeat { get; set; } = 1;

    // Chance de o cliente ser VIP, de 0 a 1
    public float VipChance { get; set; }

    // Volume dos sons dos clientes, em decibéis
    public float SoundVolume { get; set; }

    // No evento Rush hour, todo lugar livre recebe um cliente na hora
    public bool IsRush { get; set; }

    // Diz se há um pedido em andamento
    public bool HasOpenOrder => _customers.Count > 0;

    private readonly List<Customer> _customers = new();
    private readonly List<float> _freeSlots = new();
    private IReadOnlyCollection<FoodData> _menu;
    private StoreSettings _settings;
    private int _slotCount;
    private int _quickCustomers;
    private double _remainingDelay;

    // Abre a barraca: guarda a lista do que pode ser pedido, que pode mudar depois, e começa a contar o primeiro cliente.
    // O quickCustomers é quantos dos primeiros chegam rápido
    public void Open(IReadOnlyCollection<FoodData> menu, StoreSettings settings, int quickCustomers)
    {
        _menu = menu;
        _settings = settings;
        _quickCustomers = quickCustomers;
        _slotCount = settings.MaxCustomers;

        // Os lugares ficam centralizados: com 3, são esquerda, meio e direita
        for (int i = 0; i < settings.MaxCustomers; i++)
            _freeSlots.Add((i - (settings.MaxCustomers - 1) / 2f) * SlotSpacing);

        DrawDelay();
    }

    // Conta o tempo até o próximo cliente, enquanto houver lugar. Quanto mais clientes na barraca, mais devagar o tempo passa.
    // Se alguém vai embora no meio da contagem, ela volta a andar mais rápido. Os primeiros do jogo não esperam mais por isso
    public override void _Process(double delta)
    {
        if (_settings == null || _freeSlots.Count == 0) return;

        if (IsRush)
            _remainingDelay = Mathf.Min(_remainingDelay, RushDelay);

        int present = _quickCustomers > 0 ? 0 : _slotCount - _freeSlots.Count;
        float slowness = IsRush ? 1f : DelayMultiplier * Mathf.Pow(_settings.CrowdDelayMultiplier, present);
        _remainingDelay -= slowness > 0f ? delta / slowness : _remainingDelay;
        if (_remainingDelay <= 0)
            SpawnCustomer();
    }

    // Fecha a barraca: manda todos os clientes embora, e não vem mais ninguém
    public void DismissAll()
    {
        SetProcess(false);
        _customers.Clear();
        foreach (Customer customer in GetChildren().OfType<Customer>())
            customer.Dismiss();
    }

    // Sorteia o tempo até o próximo cliente, com a barraca vazia
    private void DrawDelay()
    {
        _remainingDelay = _quickCustomers > 0
            ? GD.RandRange((double)_settings.MinQuickDelay, _settings.MaxQuickDelay)
            : GD.RandRange((double)_settings.MinCustomerDelay, _settings.MaxCustomerDelay);
    }

    // Cria um cliente com um pedido sorteado, no lugar livre mais perto do meio
    private void SpawnCustomer()
    {
        float slot = _freeSlots.OrderBy(Mathf.Abs).ThenBy(_ => GD.Randi()).First();
        _freeSlots.Remove(slot);

        var customer = CustomerScene.Instantiate<Customer>();
        customer.Store = GetParent<FoodStore>();
        customer.SoundVolume = SoundVolume;
        customer.IsVip = GD.Randf() < VipChance;
        customer.Place = new Vector2(slot, 0f);
        customer.OrderCompleted += () => OnOrderCompleted(customer);
        customer.Left += () => _freeSlots.Add(slot);
        AddChild(customer);
        SortCustomer(customer);
        _customers.Add(customer);
        customer.Arrive(CreateOrder());

        _quickCustomers = Mathf.Max(_quickCustomers - 1, 0);
        DrawDelay();
    }

    // Desenha quem está no meio na frente dos outros clientes, com o balão inteiro à mostra. As comidas que caem continuam na frente de todos
    private void SortCustomer(Customer customer)
    {
        bool isMiddle = Mathf.IsZeroApprox(customer.Place.X);
        MoveChild(customer, isMiddle ? GetChildren().OfType<Customer>().Count() - 1 : 0);
    }

    // Encerra o pedido e avisa
    private void OnOrderCompleted(Customer customer)
    {
        _customers.Remove(customer);
        EmitSignal(SignalName.OrderFinished);
    }

    // Sorteia quantos e quais produtos entram no pedido, e quantas vezes cada um
    private IEnumerable<FoodData> CreateOrder()
    {
        int max = Mathf.Min(_settings.MaxOrderSize, _menu.Count);
        return _menu.OrderBy(_ => GD.Randi()).Take(GD.RandRange(1, max)).SelectMany(item => Enumerable.Repeat(item, DrawRepeat()));
    }

    // Sorteia quantas vezes o cliente quer um produto
    private int DrawRepeat()
    {
        return MaxRepeat > 1 && GD.Randf() < _settings.RepeatChance ? GD.RandRange(2, MaxRepeat) : 1;
    }
}
