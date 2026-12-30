using Godot;

// Ajustes que valem para todos os eventos. Os de cada um ficam em _Data/Events
[GlobalClass]
public partial class GameEventSettings : Resource
{
    /// <summary>Tempo mínimo, em segundos, entre um evento e outro.</summary>
    [Export(PropertyHint.Range, "0,3600,1,or_greater")] public float MinDelay { get; private set; } = 600f;

    /// <summary>Tempo máximo, em segundos, entre um evento e outro.</summary>
    [Export(PropertyHint.Range, "0,3600,1,or_greater")] public float MaxDelay { get; private set; } = 1200f;

    /// <summary>Quanto cada aperto do Botão de dinheiro dá para a loja, em partes de uma venda média dela: 0,25 é um quarto.</summary>
    [Export(PropertyHint.Range, "0,5,0.05,or_greater")] public float ButtonPressRate { get; private set; } = 0.25f;
}
