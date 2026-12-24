using Godot;
using System;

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
        ConnectOption("StatsButton", () => StatsWindow.Find(GetTree())?.OpenFor((FoodStore)Window));
    }

    // Faz uma opção do menu abrir uma parte do Shop
    private void ConnectOption(string button, ShopSection section)
    {
        ConnectOption(button, () => ShopWindow.Find(GetTree())?.OpenFor((FoodStore)Window, section));
    }

    // Faz uma opção do menu fechar o menu e executar uma ação
    private void ConnectOption(string button, Action open)
    {
        GetNode<Button>("Menu/Items/" + button).Pressed += () =>
        {
            GetNode<WindowMenu>("Menu").Hide();
            open();
        };
    }
}
