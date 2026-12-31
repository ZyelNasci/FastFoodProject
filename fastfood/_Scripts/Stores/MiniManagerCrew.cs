using Godot;
using System.Collections.Generic;
using System.Linq;

// Equipe de mini gerentes: cria um para cada vantagem de gerente comprada e escolhe a próxima barraca de cada um, sem deixar dois na mesma se der
public partial class MiniManagerCrew : Node
{
    /// <summary>Cena de um mini gerente.</summary>
    [Export] public PackedScene ManagerScene { get; private set; }

    private readonly List<MiniManager> _managers = new();
    private PrestigeManager _prestige;
    private StoreManager _storeManager;

    // Todas as barracas da cena
    private List<FoodStore> Stores => GetTree().GetNodesInGroup(FoodStore.GroupName).OfType<FoodStore>().ToList();

    // Guarda de onde vem quantos gerentes o jogador tem
    public override void _Ready()
    {
        _prestige = GetNode<PrestigeManager>("/root/PrestigeManager");
        _storeManager = GetNode<StoreManager>("../StoreManager");
    }

    // Cria os que faltam, depois de todas as barracas estarem na cena. Vale ao abrir o jogo e na hora da compra
    public override void _Process(double delta)
    {
        if (_prestige.IsTraveling || _managers.Count >= Mathf.RoundToInt(_prestige.GetBonus(PerkType.Manager))) return;

        List<FoodStore> stores = Stores;
        if (stores.Count == 0 || stores.Count < _storeManager.Count) return;

        var manager = ManagerScene.Instantiate<MiniManager>();
        manager.Crew = this;
        manager.Appear(ChooseEmptiest(stores));
        _managers.Add(manager);
    }

    // Manda um gerente para outra barraca. Se em todas já há um, ele troca de lugar com o de lá. Com uma barraca só, fica onde está
    public void SendAway(MiniManager manager)
    {
        List<FoodStore> others = Stores.Where(store => store != manager.Store).ToList();
        if (_prestige.IsTraveling || others.Count == 0) return;

        FoodStore target = ChooseEmptiest(others);
        FoodStore old = manager.Store;
        if (CountManagers(target) >= CountManagers(old))
        {
            MiniManager swapped = _managers.Find(other => other.Store == target && other.IsWalking);
            if (swapped == null) return;

            swapped.JumpTo(old);
        }

        manager.JumpTo(target);
    }

    // Sorteia uma das barracas com menos gerentes
    private FoodStore ChooseEmptiest(List<FoodStore> stores)
    {
        return stores.OrderBy(CountManagers).ThenBy(_ => GD.Randi()).First();
    }

    // Quantos gerentes estão numa barraca ou indo para ela
    private int CountManagers(FoodStore store)
    {
        return _managers.Count(manager => manager.Store == store);
    }
}
