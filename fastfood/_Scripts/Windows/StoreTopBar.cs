using Godot;

// Barra de cima da barraca: tem também o menu que desce, com as partes do Shop, e o botão do menu principal
public partial class StoreTopBar : WindowTopBar
{
    // Liga os botões e as opções do menu
    public override void _Ready()
    {
        base._Ready();
        var shop = GetNode<PixelButton>("ShopButton");
        shop.Pressed += () => GetNode<WindowMenu>("Menu").Toggle(shop);
        GetNode<PixelButton>("MainMenuButton").Pressed += () => MainMenuWindow.Find(GetTree())?.Open();

        ConnectOption("FoodsButton", ShopSection.Foods);
        ConnectOption("UpgradesButton", ShopSection.Upgrades);
        ConnectOption("SkinsButton", ShopSection.Skins);
    }

    // Faz uma opção do menu abrir uma parte do Shop
    private void ConnectOption(string button, ShopSection section)
    {
        GetNode<Button>("Menu/Items/" + button).Pressed += () =>
        {
            GetNode<WindowMenu>("Menu").Hide();
            ShopWindow.Find(GetTree())?.OpenFor((FoodStore)Window, section);
        };
    }
}
