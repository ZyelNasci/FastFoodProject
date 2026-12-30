using Godot;

// Skin na lista de uma barraca: compra com o dinheiro dela, ou troca a que está em uso
public class SkinOffer : ShopOffer
{
    private readonly FoodStore _store;
    private readonly SkinData _skin;

    public override string Title => _skin.DisplayName;
    public override Texture2D Icon { get; }
    public override string StatusText => _store.Skins.IsEquipped(_skin) ? "In use" : _store.Skins.IsOwned(_skin) ? "Use" : null;
    public override double Price => _skin.UnlockPrice;
    public override string PurchaseId => _skin.Id;

    // Explica que a compra vale só para esta barraca, e a sinergia, com quanto ela dá agora. As grátis não têm balão
    public override InfoText Details => _skin.UnlockPrice == 0 ? null
        : new InfoText(LanguageManager.Translate(Title),
            (_store.Skins.IsOwned(_skin) ? "" : LanguageManager.Translate("Only for this store, which starts using it right away.") + "\n")
            + LanguageManager.Translate("Synergy: +{0}% on sales for each other store in the group using it too.", Mathf.RoundToInt(_store.Settings.SkinSynergyBonus * 100f)),
            LanguageManager.Translate("Synergy now: +{0}%", Mathf.RoundToInt(_store.GetSkinSynergy() * 100.0)));

    // Guarda a barraca e a skin
    public SkinOffer(FoodStore store, SkinData skin)
    {
        _store = store;
        _skin = skin;
        Icon = CreatePreview(skin);
    }

    // Só não pode com a que já está em uso, ou sem dinheiro para comprar
    public override bool CanPress()
    {
        return _store.Skins.IsOwned(_skin) ? !_store.Skins.IsEquipped(_skin) : _store.Money.Total >= Price;
    }

    // Compra, ou passa a usar se a barraca já tem
    public override void Press()
    {
        if (_store.Skins.IsOwned(_skin))
            _store.Skins.Equip(_skin);
        else
            _store.Skins.TryBuy(_skin);
    }

    // Recorta um pedaço da imagem para servir de amostra: o canto da moldura, ou o enfeite da esquerda do fundo
    private static Texture2D CreatePreview(SkinData skin)
    {
        Vector2 corner = skin.Category == SkinCategory.Frame ? Vector2.Zero : new Vector2(10, 50);
        return new AtlasTexture { Atlas = skin.Texture, Region = new Rect2(corner, 26, 24) };
    }
}
