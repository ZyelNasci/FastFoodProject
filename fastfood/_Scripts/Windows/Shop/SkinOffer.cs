using Godot;

// Skin já comprada, na lista de uma barraca: só troca a que está em uso
public class SkinOffer : ShopOffer
{
    private readonly FoodStore _store;
    private readonly SkinData _skin;

    public override string Title => _skin.DisplayName;
    public override Texture2D Icon { get; }
    public override string StatusText => _store.Skins.IsEquipped(_skin) ? "In use" : "Use";
    public override double Price => 0;

    // Guarda a barraca e a skin
    public SkinOffer(FoodStore store, SkinData skin)
    {
        _store = store;
        _skin = skin;
        Icon = CreatePreview(skin);
    }

    // Só não pode com a que já está em uso
    public override bool CanPress(double money)
    {
        return !_store.Skins.IsEquipped(_skin);
    }

    // Passa a usar a skin
    public override void Press()
    {
        _store.Skins.Equip(_skin);
    }

    // Recorta um pedaço da imagem para servir de amostra: o canto da moldura, ou o enfeite da esquerda do fundo
    public static Texture2D CreatePreview(SkinData skin)
    {
        Vector2 corner = skin.Category == SkinCategory.Frame ? Vector2.Zero : new Vector2(10, 50);
        return new AtlasTexture { Atlas = skin.Texture, Region = new Rect2(corner, 26, 24) };
    }
}
