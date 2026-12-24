using Godot;

// Oferta de uma skin: compra, ou troca pela que está em uso
public class SkinOffer : ShopOffer
{
    // Parte da imagem da janela que serve de amostra: o canto de cima, com a barra
    private static readonly Rect2 PreviewRegion = new(0, 0, 26, 24);

    private readonly SkinData _skin;

    public override string Title => _skin.DisplayName;
    public override Texture2D Icon { get; }
    public override string StatusText => Store.Skins.Equipped == _skin ? "In use" : Store.Skins.IsOwned(_skin) ? "Use" : null;
    public override double Price => _skin.UnlockPrice;

    // Guarda a skin e prepara a amostra
    public SkinOffer(FoodStore store, SkinData skin) : base(store)
    {
        _skin = skin;
        Icon = new AtlasTexture { Atlas = skin.Texture, Region = PreviewRegion };
    }

    // Só não pode com a que já está em uso, ou sem dinheiro para comprar
    public override bool CanPress(double money)
    {
        return Store.Skins.IsOwned(_skin) ? Store.Skins.Equipped != _skin : money >= Price;
    }

    // Compra, ou passa a usar se já foi comprada
    public override void Press()
    {
        if (Store.Skins.IsOwned(_skin))
            Store.Skins.Equip(_skin);
        else
            Store.Skins.TryBuy(_skin);
    }
}
