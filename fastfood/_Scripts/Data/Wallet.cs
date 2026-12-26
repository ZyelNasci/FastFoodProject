using System;

// Uma quantia de dinheiro que entra e sai, contada até os centavos. Cada barraca tem a dela, e o menu principal tem a segunda moeda
public class Wallet
{
    // Avisa que o total mudou
    public event Action<double> Changed;

    public double Total { get; private set; }

    // Começa com um valor, que pode vir do save
    public Wallet(double total = 0)
    {
        Total = total;
    }

    // Soma um valor
    public void Add(double value)
    {
        SetTotal(Total + value);
    }

    // Gasta um valor. Devolve falso, sem gastar nada, se o dinheiro não dá
    public bool TrySpend(double value)
    {
        if (Total < value) return false;

        SetTotal(Total - value);
        return true;
    }

    // Esvazia
    public void Clear()
    {
        SetTotal(0);
    }

    // Muda o total e avisa
    private void SetTotal(double total)
    {
        // Sem isso, somar centavos muitas vezes deixa uma sobra minúscula, e poderia faltar para uma compra exata
        Total = Math.Round(total, 2);
        Changed?.Invoke(Total);
    }
}
