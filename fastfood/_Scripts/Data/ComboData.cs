using Godot;
using System.Collections.Generic;
using System.Linq;

// Dados de um combo, que é uma receita: comidas que, à venda juntas na mesma barraca, rendem mais. O jogador descobre ao montar.
// Para criar um novo, crie um arquivo deste tipo em _Data/Combos
[GlobalClass]
public partial class ComboData : Resource
{
    /// <summary>Nome que aparece quando o combo é montado.</summary>
    [Export] public string DisplayName { get; private set; } = "";

    /// <summary>Frase curta sobre ele, que aparece na tela de Receitas. Precisa caber em duas linhas.</summary>
    [Export] public string Details { get; private set; } = "";

    /// <summary>Comidas que precisam estar à venda, uma de cada categoria.</summary>
    [Export] public FoodData[] Foods { get; private set; } = System.Array.Empty<FoodData>();

    /// <summary>Quanto todas as vendas da barraca rendem a mais: 0,2 é 20%.</summary>
    [Export(PropertyHint.Range, "0,2,0.01,or_greater")] public float Bonus { get; private set; } = 0.25f;

    // Bônus em porcentagem, para os textos
    public int BonusPercent => Mathf.RoundToInt(Bonus * 100f);

    // Preço para comprar todas as comidas dele
    public int UnlockPrice => Foods.Sum(food => food.UnlockPrice);

    // Nome usado no save, que é o nome do arquivo
    public string Id => ResourcePath.GetFile().GetBaseName();

    // Descreve o combo em uma linha: o nome, as comidas e quanto ele rende a mais
    public string Describe()
    {
        return LanguageManager.Translate("{0} combo: {1} (+{2}%)", LanguageManager.Translate(DisplayName), ListFoods(), BonusPercent);
    }

    // Os nomes das comidas em uma linha
    public string ListFoods()
    {
        return string.Join(" + ", Foods.Select(food => LanguageManager.TranslateInline(food.DisplayName)));
    }

    // Diz se todas as comidas do combo estão entre estas
    public bool IsMadeBy(IReadOnlyCollection<FoodData> foods)
    {
        return Foods.Length > 0 && Foods.All(foods.Contains);
    }
}
