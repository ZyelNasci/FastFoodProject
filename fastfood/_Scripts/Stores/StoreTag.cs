using Godot;

// Etiqueta grande no topo da barraca, com uma imagem e um texto curto ou uma marca. Salta ao aparecer
public partial class StoreTag : PanelContainer
{
    /// <summary>Lugar do centro da etiqueta, dentro da barraca.</summary>
    [Export] public Vector2 Center { get; private set; } = new(0f, -84f);

    // Altura na frente do menu aberto na barraca, que cobre o lugar da etiqueta
    private const int OverMenuZIndex = 10;

    /// <summary>Marca de que a barraca tem o item.</summary>
    [Export] public Texture2D CheckMark { get; private set; }

    /// <summary>Marca de que a barraca não tem o item.</summary>
    [Export] public Texture2D CrossMark { get; private set; }

    /// <summary>Cor que apaga a etiqueta quando a barraca não tem o item.</summary>
    [Export] public Color MissingColor { get; private set; } = new(0.62f, 0.6f, 0.62f);

    /// <summary>Cor da etiqueta quando a barraca vai receber a compra.</summary>
    [Export] public Color BuyColor { get; private set; } = new(0.5f, 1f, 0.42f);

    // Mostra a etiqueta, ou só atualiza se ela já está na tela
    public void Display(StoreNote note)
    {
        var icon = GetNode<TextureRect>("Row/Icon");
        icon.Texture = note.Icon;
        icon.CustomMinimumSize = note.Icon.GetSize() * note.IconScale;

        var text = GetNode<Label>("Row/Text");
        text.Text = note.Text;
        text.Visible = note.Text != "";

        var mark = GetNode<TextureRect>("Row/Mark");
        mark.Visible = note.HasItem != null;
        mark.Texture = note.HasItem == true ? CheckMark : CrossMark;

        // Só o fundo e a imagem apagam. A marca continua com a cor dela
        bool isDimmed = note.WillBuy == false || (note.WillBuy == null && note.HasItem == false);
        icon.SelfModulate = isDimmed ? MissingColor : Colors.White;
        SelfModulate = note.WillBuy == true ? BuyColor : icon.SelfModulate;

        ZIndex = GetParent<FoodStore>().Attached == null ? 0 : OverMenuZIndex;
        Size = GetCombinedMinimumSize();
        Position = (Center - Size * Scale / 2f).Round();
        if (Visible) return;

        Show();
        Juice.Of(this).PopIn();
    }
}
