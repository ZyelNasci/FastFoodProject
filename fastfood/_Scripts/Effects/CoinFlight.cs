using Godot;
using System;

// Moedas que pulam de um ponto e voam até outro, como do balcão até o visor. É só visual: o dinheiro já entrou
public partial class CoinFlight : Node2D
{
    private const float FlightDuration = 0.55f;
    private const float Interval = 0.06f;
    private const int MaxCoins = 8;
    private static readonly Color CoinColor = new("ffc825");

    private Vector2[] _peaks;
    private Vector2 _start;
    private Vector2 _end;
    private Action<int> _arrived;
    private float _time;
    private int _arrivedCount;

    // Solta as moedas, mais moedas para valores maiores. O arrived é chamado a cada uma que chega, com o número dela
    public static void Play(Node parent, Vector2 start, Vector2 end, double value, Action<int> arrived)
    {
        int count = Mathf.Clamp(1 + (int)(value / 5), 2, MaxCoins);
        var flight = new CoinFlight { _start = start, _end = end, _arrived = arrived, _peaks = new Vector2[count] };
        for (int i = 0; i < count; i++)
            flight._peaks[i] = start + new Vector2((GD.Randf() - 0.5f) * 90f, -30f - GD.Randf() * 45f);

        parent.AddChild(flight);
    }

    // Avança o voo, avisa cada chegada e se remove no fim
    public override void _Process(double delta)
    {
        _time += (float)delta;
        while (_arrivedCount < _peaks.Length && GetProgress(_arrivedCount) >= 1f)
            _arrived(_arrivedCount++);

        if (_arrivedCount == _peaks.Length)
            QueueFree();
        else
            QueueRedraw();
    }

    // Desenha as moedas que estão voando
    public override void _Draw()
    {
        for (int i = _arrivedCount; i < _peaks.Length; i++)
        {
            float progress = GetProgress(i);
            if (progress <= 0f) continue;

            // Curva que sobe até perto do pico e desce acelerando até o destino
            float eased = Mathf.Lerp(progress, progress * progress, 0.6f);
            Vector2 position = _start.Lerp(_peaks[i], eased).Lerp(_peaks[i].Lerp(_end, eased), eased);
            PixelShapes.Draw(this, PixelShape.Coin, position, CoinColor, _time + i * 0.1f, 1);
        }
    }

    // Quanto do caminho uma moeda já fez, de 0 a 1. Elas saem uma depois da outra
    private float GetProgress(int index)
    {
        return Mathf.Clamp((_time - index * Interval) / FlightDuration, 0f, 1f);
    }
}
