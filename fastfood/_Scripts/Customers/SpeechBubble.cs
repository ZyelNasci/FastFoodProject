using Godot;
using System.Collections.Generic;

// Balão de fala com os ícones do que ainda falta entregar. A posição do nó é a ponta do balão
public partial class SpeechBubble : Node2D
{
    private PanelContainer _panel;
    private HBoxContainer _icons;
    private Sprite2D _tail;

    // Guarda as partes do balão
    public override void _Ready()
    {
        _panel = GetNode<PanelContainer>("Panel");
        _icons = GetNode<HBoxContainer>("Panel/Icons");
        _tail = GetNode<Sprite2D>("Tail");
    }

    // Mostra um ícone por produto. Sem produtos, o balão some
    public void ShowItems(IReadOnlyCollection<FoodData> items)
    {
        foreach (Node icon in _icons.GetChildren())
        {
            _icons.RemoveChild(icon);
            icon.QueueFree();
        }

        foreach (FoodData item in items)
        {
            _icons.AddChild(new TextureRect
            {
                Texture = item.Texture,
                StretchMode = TextureRect.StretchModeEnum.KeepCentered,
                MouseFilter = Control.MouseFilterEnum.Ignore
            });
        }

        Visible = items.Count > 0;
        FitToIcons();
    }

    // Ajusta o tamanho do balão aos ícones, centralizado em cima da ponta
    private void FitToIcons()
    {
        Vector2 size = _panel.GetCombinedMinimumSize();
        float tailHeight = _tail.Texture.GetHeight() - 1;

        _panel.Size = size;
        _panel.Position = new Vector2(Mathf.Round(-size.X / 2f), -size.Y - tailHeight);
    }
}
