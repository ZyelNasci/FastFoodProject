using Godot;

// Ajustes do prestígio: a ordem dos universos, as metas e os prêmios
[GlobalClass]
public partial class PrestigeSettings : Resource
{
    /// <summary>Universos, na ordem em que o jogador passa por eles. O primeiro é o do começo do jogo, e cada prestígio leva ao seguinte.
    /// Para mudar a ordem, arraste os itens da lista.</summary>
    [Export] public UniverseData[] Universes { get; private set; } = System.Array.Empty<UniverseData>();

    /// <summary>Quantos Royalties o jogador precisa ganhar em cada universo para liberar o próximo prestígio, na ordem dos universos. O que ele gasta também conta.
    /// Se faltar alguma, vale a última.</summary>
    [Export] public double[] Goals { get; private set; } = { 150000000.0 };

    /// <summary>Quanto cada prestígio soma na parte dos Royalties: 0,1 são 10 pontos, como de 50% para 60%.</summary>
    [Export(PropertyHint.Range, "0,1,0.01")] public float RoyaltyRatePerPrestige { get; private set; } = 0.1f;

    /// <summary>Quanto cada prestígio dá mais estrelas que o anterior: 0,55 soma 55% do primeiro a cada um. O total não muda, porque é sempre o preço
    /// da árvore inteira.</summary>
    [Export(PropertyHint.Range, "0,5,0.05,or_greater")] public float StarGrowth { get; private set; } = 0.55f;
}
