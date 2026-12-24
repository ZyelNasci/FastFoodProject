using Godot;

// Base das abas das janelas de lista. Cada tipo de aba diz o que aparece na lista
public abstract partial class ShopTab : TextButton
{
    /// <summary>Título que aparece em cima da lista.</summary>
    [Export] public string Title { get; private set; } = "";
}
