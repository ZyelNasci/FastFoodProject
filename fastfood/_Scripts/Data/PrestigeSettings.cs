using Godot;

// Ajustes do prestígio: a ordem dos universos, as metas e os prêmios
[GlobalClass]
public partial class PrestigeSettings : Resource
{
    /// <summary>Universos, na ordem em que o jogador passa por eles. O primeiro é o do começo do jogo, e cada prestígio leva ao seguinte.
    /// Para mudar a ordem, arraste os itens da lista.</summary>
    [Export] public UniverseData[] Universes { get; private set; } = System.Array.Empty<UniverseData>();

    /// <summary>Quantos Royalties o jogador precisa ganhar no universo para liberar o primeiro prestígio. O que ele gasta também conta.</summary>
    [Export(PropertyHint.Range, "1,1000000000,1,or_greater")] public double FirstGoal { get; private set; } = 10000000.0;

    /// <summary>Quantas vezes maior fica a meta a cada prestígio.</summary>
    [Export(PropertyHint.Range, "1,20,0.1,or_greater")] public float GoalMultiplier { get; private set; } = 4f;

    /// <summary>Quanto cada prestígio soma na parte dos Royalties: 0,1 são 10 pontos, como de 50% para 60%.</summary>
    [Export(PropertyHint.Range, "0,1,0.01")] public float RoyaltyRatePerPrestige { get; private set; } = 0.1f;

    /// <summary>Estrelas do primeiro prestígio, com a meta exata. Passar da meta dá mais: com 4 vezes a meta, são o dobro.</summary>
    [Export(PropertyHint.Range, "1,100,1,or_greater")] public int FirstStars { get; private set; } = 3;

    /// <summary>Quantas estrelas a mais cada prestígio seguinte dá.</summary>
    [Export(PropertyHint.Range, "0,100,1,or_greater")] public int ExtraStarsPerPrestige { get; private set; } = 2;
}
