using Godot;
using System.Collections.Generic;

// Estatísticas de uma barraca. O faturamento, as comidas vendidas e os clientes atendidos ficam salvos
public class StoreStats
{
    private const string EarnedKey = "earned";
    private const string FoodsKey = "foods_sold";
    private const string CustomersKey = "customers_served";

    // Período usado para medir a média por segundo, em segundos
    private const double Window = 60.0;

    // Com menos tempo aberta do que isto, em segundos, a primeira venda daria um valor alto demais
    private const double MinElapsed = 15.0;

    // Tudo que a barraca já faturou
    public double TotalEarned { get; private set; }

    // Quantas comidas ela já vendeu
    public long FoodsSold { get; private set; }

    // Quantos clientes ela já atendeu até o fim do pedido
    public long CustomersServed { get; private set; }

    private readonly Queue<(double Time, double Value)> _recent = new();
    private readonly double _openedAt = Now;

    // Tempo desde que o jogo abriu, em segundos
    private static double Now => Time.GetTicksMsec() / 1000.0;

    // Registra um cliente atendido
    public void AddCustomer()
    {
        CustomersServed++;
    }

    // Registra uma comida vendida
    public void AddSale(double value)
    {
        TotalEarned += value;
        FoodsSold++;
        _recent.Enqueue((Now, value));
        DropOld();
    }

    // Registra uma gorjeta, que entra no faturamento sem contar como comida vendida
    public void AddTip(double value)
    {
        TotalEarned += value;
        _recent.Enqueue((Now, value));
        DropOld();
    }

    // Calcula a média por segundo das vendas do último minuto. Aberta há menos tempo, usa só esse tempo
    public double GetPerSecond()
    {
        DropOld();

        double sum = 0;
        foreach (var (_, value) in _recent)
            sum += value;

        return sum / Mathf.Clamp(Now - _openedAt, MinElapsed, Window);
    }

    // Lê os números do save
    public void Load(ConfigFile data, string section)
    {
        TotalEarned = data.GetValue(section, EarnedKey, 0.0).AsDouble();
        FoodsSold = data.GetValue(section, FoodsKey, 0).AsInt64();
        CustomersServed = data.GetValue(section, CustomersKey, 0).AsInt64();
    }

    // Escreve os números no save
    public void Save(ConfigFile data, string section)
    {
        data.SetValue(section, EarnedKey, TotalEarned);
        data.SetValue(section, FoodsKey, FoodsSold);
        data.SetValue(section, CustomersKey, CustomersServed);
    }

    // Esquece as vendas de mais de um minuto atrás
    private void DropOld()
    {
        while (_recent.Count > 0 && Now - _recent.Peek().Time > Window)
            _recent.Dequeue();
    }
}
