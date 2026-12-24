using Godot;
using System.Globalization;

// Autoload. Guarda o dinheiro do jogador, somado de todas as barracas
public partial class MoneyManager : Node
{
    private const string Section = "player";
    private const string TotalKey = "money";

    // Avisa que o total mudou
    [Signal] public delegate void TotalChangedEventHandler(double total);

    public double Total { get; private set; }

    private SaveManager _save;

    // Carrega o total salvo e passa a participar do save
    public override void _Ready()
    {
        _save = GetNode<SaveManager>("/root/SaveManager");
        Total = _save.Data.GetValue(Section, TotalKey, 0.0).AsDouble();
        _save.Saving += data => data.SetValue(Section, TotalKey, Total);
        _save.ProgressReset += () => SetTotal(0);
    }

    // Soma um valor ao total e salva
    public void Add(double value)
    {
        SetTotal(Total + value);
        _save.RequestSave();
    }

    // Gasta um valor e salva. Devolve falso, sem gastar nada, se o dinheiro não dá
    public bool TrySpend(double value)
    {
        if (Total < value) return false;

        SetTotal(Total - value);
        _save.RequestSave();
        return true;
    }

    // Escreve um valor do jeito que ele aparece no jogo
    public static string Format(double value)
    {
        return "$ " + value.ToString("N0", CultureInfo.InvariantCulture);
    }

    // Muda o total e avisa
    private void SetTotal(double total)
    {
        Total = total;
        EmitSignal(SignalName.TotalChanged, Total);
    }
}
