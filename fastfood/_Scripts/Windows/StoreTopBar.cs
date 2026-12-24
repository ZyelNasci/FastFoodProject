using Godot;

// Barra de cima da barraca: tem também o botão de configuração, com o menu que desce
public partial class StoreTopBar : WindowTopBar
{
    // Liga o botão de configuração e as opções do menu
    public override void _Ready()
    {
        base._Ready();
        var settings = GetNode<PixelButton>("SettingsButton");
        var menu = GetNode<WindowMenu>("Menu");

        settings.Pressed += () => menu.Toggle(settings);
        GetNode<Button>("Menu/Items/ShopButton").Pressed += () =>
        {
            menu.Hide();
            ShopWindow.Find(GetTree())?.OpenFor((FoodStore)Window);
        };
        GetNode<Button>("Menu/Items/MainMenuButton").Pressed += () =>
        {
            menu.Hide();
            MainMenuWindow.Find(GetTree())?.Open();
        };
    }
}
