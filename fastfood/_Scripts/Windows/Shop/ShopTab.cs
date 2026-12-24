using Godot;
using System.Collections.Generic;

// Base das abas do Shop. Cada tipo de aba diz quais ofertas aparecem na lista
public abstract partial class ShopTab : TextButton
{
    /// <summary>Título que aparece em cima da lista.</summary>
    [Export] public string Title { get; private set; } = "";

    // Cria as ofertas desta aba para uma barraca
    public abstract IEnumerable<ShopOffer> CreateOffers(FoodStore store, ContentCatalog catalog);
}
