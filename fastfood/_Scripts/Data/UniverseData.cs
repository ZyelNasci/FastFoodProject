using Godot;

// Dados de um universo. O que muda de um para outro são os clientes.
// Para criar um novo, crie um arquivo deste tipo em _Data/Universes e ponha na lista do PrestigeSettings, que dá a ordem
[GlobalClass]
public partial class UniverseData : Resource
{
    /// <summary>Nome que aparece no jogo.</summary>
    [Export] public string DisplayName { get; private set; } = "";

    /// <summary>Peças e cores dos clientes deste universo.</summary>
    [Export] public CustomerAppearanceData Appearance { get; private set; }
}
