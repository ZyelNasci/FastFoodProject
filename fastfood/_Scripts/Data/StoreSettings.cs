using Godot;

// Ajustes de funcionamento de uma barraca
[GlobalClass]
public partial class StoreSettings : Resource
{
    /// <summary>Tempo mínimo, em segundos, até o próximo cliente aparecer.</summary>
    [Export(PropertyHint.Range, "0,60,0.1,or_greater")] public float MinCustomerDelay { get; private set; } = 2f;

    /// <summary>Tempo máximo, em segundos, até o próximo cliente aparecer.</summary>
    [Export(PropertyHint.Range, "0,60,0.1,or_greater")] public float MaxCustomerDelay { get; private set; } = 6f;

    /// <summary>Quantos produtos diferentes um pedido pode ter, no máximo.</summary>
    [Export(PropertyHint.Range, "1,5,1,or_greater")] public int MaxOrderSize { get; private set; } = 3;

    /// <summary>Chance de cada produto do pedido vir repetido, com a vantagem do prestígio que libera isso: 0,3 é 30%.</summary>
    [Export(PropertyHint.Range, "0,1,0.01")] public float RepeatChance { get; private set; } = 0.3f;

    /// <summary>Tempo, em segundos, para repor o balcão depois que o pedido acaba.</summary>
    [Export(PropertyHint.Range, "0,10,0.1,or_greater")] public float RestockDelay { get; private set; } = 0.3f;

    /// <summary>Quantos clientes a barraca atende ao mesmo tempo, no máximo. Com mais de 1, o balcão repõe cada produto logo depois da entrega.</summary>
    [Export(PropertyHint.Range, "1,3,1")] public int MaxCustomers { get; private set; } = 3;

    /// <summary>Quanto a espera pelo próximo aumenta a cada cliente que já está na barraca. Com 2, o segundo demora 2 vezes mais, e o terceiro, 4 vezes.</summary>
    [Export(PropertyHint.Range, "1,5,0.1,or_greater")] public float CrowdDelayMultiplier { get; private set; } = 2f;

    /// <summary>Chance de um cliente dar gorjeta ao receber tudo, sem o upgrade: 0,02 é 2%.</summary>
    [Export(PropertyHint.Range, "0,1,0.01")] public float TipChance { get; private set; } = 0.02f;

    /// <summary>Tamanho da gorjeta, em relação ao que o cliente pagou: 1 é o mesmo valor do pedido.</summary>
    [Export(PropertyHint.Range, "0,5,0.1,or_greater")] public float TipRate { get; private set; } = 1f;

    /// <summary>Quantas vezes mais o cliente VIP paga. Ele só aparece com o upgrade.</summary>
    [Export(PropertyHint.Range, "1,20,0.5,or_greater")] public float VipMultiplier { get; private set; } = 5f;

    /// <summary>Tempo, em segundos com cliente esperando, até a sequência de entregas na mão acabar.</summary>
    [Export(PropertyHint.Range, "1,60,0.5,or_greater")] public float StreakTime { get; private set; } = 8f;

    /// <summary>Quantas entregas seguidas contam, no máximo, para o bônus da sequência.</summary>
    [Export(PropertyHint.Range, "1,50,1,or_greater")] public int StreakLimit { get; private set; } = 10;

    /// <summary>Quanto cada nível de uma comida aumenta o valor dela: 0,05 é 5%.</summary>
    [Export(PropertyHint.Range, "0,1,0.01,or_greater")] public float FoodLevelBonus { get; private set; } = 0.05f;

    /// <summary>Nível máximo de uma comida.</summary>
    [Export(PropertyHint.Range, "1,100,1,or_greater")] public int MaxFoodLevel { get; private set; } = 100;

    /// <summary>Preço do primeiro nível de uma comida, em quantas vezes o valor dela.</summary>
    [Export(PropertyHint.Range, "1,100,1,or_greater")] public float FoodLevelPriceRate { get; private set; } = 10f;

    /// <summary>Quantas vezes mais caro fica cada nível seguinte de uma comida.</summary>
    [Export(PropertyHint.Range, "1,10,0.01,or_greater")] public float FoodLevelPriceMultiplier { get; private set; } = 1.08f;

    /// <summary>Sinergia: quanto cada loja do mesmo grupo com a mesma moldura, ou com o mesmo fundo, aumenta as vendas: 0,05 é 5%. As skins grátis não contam.</summary>
    [Export(PropertyHint.Range, "0,1,0.01,or_greater")] public float SkinSynergyBonus { get; private set; } = 0.05f;

    /// <summary>Quantos clientes chegam rápido quando o jogador abre o jogo pela primeira vez.</summary>
    [Export(PropertyHint.Range, "0,10,1,or_greater")] public int QuickCustomers { get; private set; } = 3;

    /// <summary>Tempo mínimo, em segundos, até cada um desses primeiros clientes.</summary>
    [Export(PropertyHint.Range, "0,60,0.1,or_greater")] public float MinQuickDelay { get; private set; } = 2f;

    /// <summary>Tempo máximo, em segundos, até cada um desses primeiros clientes.</summary>
    [Export(PropertyHint.Range, "0,60,0.1,or_greater")] public float MaxQuickDelay { get; private set; } = 5f;

    // Diz se a barraca atende mais de um cliente ao mesmo tempo
    public bool IsCrowded => MaxCustomers > 1;
}
