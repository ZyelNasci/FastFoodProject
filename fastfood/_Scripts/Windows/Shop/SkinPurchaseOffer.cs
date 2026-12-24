using Godot;

// Skin à venda no menu principal. Depois de comprada, qualquer barraca pode usar
public class SkinPurchaseOffer : ShopOffer
{
    private readonly SkinManager _skins;
    private readonly SkinData _skin;

    public override string Title => _skin.DisplayName;
    public override Texture2D Icon { get; }
    public override string StatusText => _skins.IsOwned(_skin) ? "Owned" : null;
    public override double Price => _skin.UnlockPrice;

    // Explica onde usar a skin depois da compra
    public override InfoText Details => new(LanguageManager.Translate(Title), LanguageManager.Translate("Buy it once and use it in every store. To change it, open Skins in the list button of the store."));

    // Guarda a skin e quem faz a compra
    public SkinPurchaseOffer(SkinManager skins, SkinData skin)
    {
        _skins = skins;
        _skin = skin;
        Icon = SkinOffer.CreatePreview(skin);
    }

    // Só não pode com a que já foi comprada, ou sem dinheiro
    public override bool CanPress(double money)
    {
        return !_skins.IsOwned(_skin) && money >= Price;
    }

    // Compra a skin
    public override void Press()
    {
        _skins.TryBuy(_skin);
    }
}
