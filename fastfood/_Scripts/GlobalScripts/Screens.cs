using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

// Os monitores do computador, em posições do jogo. O ponto 0, 0 é sempre o canto do monitor principal, então um monitor à esquerda
// dele tem x negativo, e os lugares salvos valem com qualquer quantidade de monitores. A barra de tarefas não conta
public static class Screens
{
    private static List<Rect2> _areas = new() { new Rect2(0f, 0f, 1920f, 1080f) };

    // Avisa que um monitor foi ligado, desligado ou mudou de tamanho
    public static event Action Changed;

    // Monitor principal
    public static Rect2 Main => _areas[0];

    // Área que cobre todos. Se eles têm alturas diferentes, um pedaço dela não aparece em nenhum
    public static Rect2 All { get; private set; } = _areas[0];

    // Troca a lista de monitores. O primeiro é o principal
    public static void Set(List<Rect2> areas)
    {
        _areas = areas;
        All = areas.Aggregate((a, b) => a.Merge(b));
        Changed?.Invoke();
    }

    // Monitor onde está um ponto, ou o mais perto dele
    public static Rect2 At(Vector2 point)
    {
        return _areas.MinBy(area => point.DistanceSquaredTo(point.Clamp(area.Position, area.End)));
    }

    // Monitor onde está o meio de uma área
    public static Rect2 At(Rect2 area)
    {
        return At(area.GetCenter());
    }
}
