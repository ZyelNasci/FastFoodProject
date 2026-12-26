using Godot;
using System;

// Botões da barraca: os da barra de cima, com o menu que desce e o menu principal, e os de upgrades e de comidas, que ficam no visor de dinheiro
public partial class StoreTopBar : WindowTopBar
{
    private FoodStore Store => (FoodStore)Window;

    // Liga os botões e as opções do menu
    public override void _Ready()
    {
        base._Ready();
        var list = GetNode<PixelButton>("ListButton");
        list.Pressed += () =>
        {
            // O dropdown cai no mesmo lugar do menu que estiver por cima da barraca, então toma a vez dele
            if (Store.Attached is { IsOver: true })
                Store.Attached.Close();
            GetNode<WindowMenu>("Menu").Toggle(list);
        };
        GetNode<PixelButton>("MainMenuButton").Pressed += () => MainMenuWindow.Find(GetTree())?.Open();

        ConnectSection("UpgradesButton", ShopSection.Upgrades);
        ConnectSection("FoodsButton", ShopSection.Foods);
        ConnectOption("SkinsButton", () => Store.Shop.OpenSection(ShopSection.Skins));
        ConnectOption("StatsButton", () => Store.StatsMenu.OpenBeside());
    }

    // Faz um botão do visor abrir e fechar uma parte do Shop, e liga a bolinha dele
    private void ConnectSection(string name, ShopSection section)
    {
        var button = GetNode<PixelButton>(name);
        button.Pressed += () => Store.Shop.Toggle(section);
        Store.OpenSectionChanged += () => button.SetActive(Store.OpenSection == section);
        Store.Ready += () => button.GetNode<ShopBadge>("Badge").Setup(Store);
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
