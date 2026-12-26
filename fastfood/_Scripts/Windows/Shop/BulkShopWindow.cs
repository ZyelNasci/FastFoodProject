using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

// Janela que compra upgrades ou comidas para todas as lojas de uma vez. Abre pelo menu principal e mostra uma parte por vez
public partial class BulkShopWindow : OfferWindow
{
    private const string GroupName = "BulkShopWindow";

    // Avisa que algo mudou nas lojas, ou que uma parte abriu ou fechou
    public event Action Changed;

    // Parte aberta agora, ou nulo
    public ShopSection? OpenSection { get; private set; }

    // Lojas que já avisam esta janela quando algo muda nelas
    private readonly HashSet<FoodStore> _watched = new();

    // Todas as lojas do jogador
    private IEnumerable<FoodStore> Stores => GetTree().GetNodesInGroup(FoodStore.GroupName).OfType<FoodStore>();

    // Procura esta janela na cena
    public static BulkShopWindow Find(SceneTree tree)
    {
        return tree.GetFirstNodeInGroup(GroupName) as BulkShopWindow;
    }

    // Entra no grupo, para o menu principal achar, e acompanha as lojas. As do save entram na cena logo depois
    public override void _Ready()
    {
        base._Ready();
        AddToGroup(GroupName);
        GetNode<StoreManager>("../StoreManager").CountChanged += WatchStores;
        Callable.From(WatchStores).CallDeferred();
    }

    // Abre uma parte, no lugar do menu principal
    public void OpenFor(MainMenuWindow menu, ShopSection section)
    {
        GetNode<Label>("Title").Text = section.ToString();
        ShowTabs(GetTabs(section).ToList());
        AttachTo(menu);
        OpenSection = section;
        Changed?.Invoke();
    }

    // Fecha e avisa
    public override void Close()
    {
        base.Close();
        OpenSection = null;
        Changed?.Invoke();
    }

    // Cria todas as ofertas de uma parte, mesmo com a janela fechada
    public IEnumerable<ShopOffer> CreateOffers(ShopSection section)
    {
        return GetTabs(section).SelectMany(GetOffers);
    }

    // Mostra as ofertas da aba
    protected override IEnumerable<ShopOffer> GetOffers(ShopTab tab)
    {
        return ((BulkTab)tab).CreateOffers(() => Stores, Catalog);
    }

    // Abas de uma parte
    private IEnumerable<BulkTab> GetTabs(ShopSection section)
    {
        return Tabs.Cast<BulkTab>().Where(tab => tab.Section == section);
    }

    // Passa a acompanhar as lojas novas, porque o dinheiro e as compras de cada uma mudam os valores daqui
    private void WatchStores()
    {
        foreach (FoodStore store in Stores)
        {
            if (!_watched.Add(store)) continue;

            store.ShopChanged += OnStoresChanged;
            store.Money.Changed += _ => OnStoresChanged();
        }

        OnStoresChanged();
    }

    // Atualiza as linhas e avisa
    private void OnStoresChanged()
    {
        RefreshItems();
        Changed?.Invoke();
    }
}
