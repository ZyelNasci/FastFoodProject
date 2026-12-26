using Godot;
using System.Linq;

// Autoload. Guarda a segunda moeda, a do menu principal, que soma tudo que entra em todas as barracas.
// O dinheiro de cada barraca fica nela mesma
public partial class MoneyManager : Node
{
    private const string Section = "player";
    private const string CoinsKey = "coins";

    // Segunda moeda. Gastar o dinheiro de uma barraca não mexe nela
    public Wallet Coins { get; private set; }

    // Carrega o total salvo e passa a participar do save
    public override void _Ready()
    {
        var save = GetNode<SaveManager>("/root/SaveManager");
        Coins = new Wallet(Load(save.Data));
        Coins.Changed += _ => save.RequestSave();
        save.Saving += data => data.SetValue(Section, CoinsKey, Coins.Total);
        save.ProgressReset += Coins.Clear;
    }

    // Escreve um valor da segunda moeda, com o símbolo dela. As fontes do jogo desenham ele como uma pedra preciosa
    public static string FormatCoins(double value, int decimals = 0)
    {
        return "◆ " + LanguageManager.FormatNumber(decimals == 0 ? DropCents(value) : value, decimals);
    }

    // Escreve um valor do dinheiro das barracas com os centavos, se houver
    public static string FormatExact(double value)
    {
        double rounded = System.Math.Round(value, 2);
        return "$ " + LanguageManager.FormatNumber(rounded, rounded % 1.0 == 0.0 ? 0 : 2);
    }

    // Escreve um preço para caber num botão. A partir de um milhão fica curto, como "$ 2,55M", e arredonda para cima, para não
    // parecer mais barato do que é
    public static string FormatPrice(double value)
    {
        const double million = 1000000.0;
        return value < million ? Format(value) : $"$ {LanguageManager.FormatNumber(System.Math.Ceiling(value / million * 100.0) / 100.0, 2)}M";
    }

    // Tira os centavos. Arredondar para cima mostraria um dinheiro que ainda não dá para a compra
    private static double DropCents(double value)
    {
        const double tolerance = 0.001;
        return System.Math.Floor(value + tolerance);
    }

    // Escreve um valor do dinheiro das barracas, sem os centavos
    public static string Format(double value)
    {
        return "$ " + LanguageManager.FormatNumber(DropCents(value));
    }

    // Lê o total do save. Num save de antes da segunda moeda, começa com o que as barracas já faturaram
    private static double Load(ConfigFile data)
    {
        if (data.HasSectionKey(Section, CoinsKey)) return data.GetValue(Section, CoinsKey).AsDouble();

        return data.GetSections().Sum(section => data.GetValue(section, StoreStats.EarnedKey, 0.0).AsDouble());
    }
}
