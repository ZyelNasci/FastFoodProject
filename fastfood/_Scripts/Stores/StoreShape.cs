using Godot;
using System.Collections.Generic;
using System.Linq;

// Reconhece o desenho que as barracas encaixadas formam
public static class StoreShape
{
    // Quantas barracas o L precisa ter em pé, contando a do canto
    private const int MinHeight = 3;

    // Quantas barracas o L precisa ter embaixo, sem contar a do canto
    private const int MinBeside = 2;

    // Diz se algum conjunto de barracas encaixadas forma um L
    public static bool HasL(List<FoodStore> stores)
    {
        return HasShape(stores, IsL);
    }

    // Diz se algum conjunto de barracas encaixadas forma um quadrado de 2 por 2
    public static bool HasSquare(List<FoodStore> stores)
    {
        return HasShape(stores, IsSquare);
    }

    // Confere o desenho de cada conjunto. Com uma barraca na mão do jogador, espera ele soltar
    private static bool HasShape(List<FoodStore> stores, System.Func<List<Rect2>, bool> isShape)
    {
        if (stores.Any(store => store.IsHeld)) return false;

        return StoreGroupManager.FindClusters(stores.ToList<FloatingWindow>())
            .Any(cluster => isShape(cluster.Select(store => store.SnapRect).ToList()));
    }

    // Diz se são 4 áreas em 2 colunas e 2 fileiras, sem nenhuma sobrando
    private static bool IsSquare(List<Rect2> areas)
    {
        if (areas.Count != 4) return false;

        Rect2 corner = areas.MinBy(area => area.Position.X + area.Position.Y);
        List<Vector2> others = areas.Where(area => area != corner).Select(area => area.GetCenter()).ToList();
        return others.Count(center => center.X > corner.End.X && IsBetween(center.Y, corner.Position.Y, corner.End.Y)) == 1
            && others.Count(center => center.Y > corner.End.Y && IsBetween(center.X, corner.Position.X, corner.End.X)) == 1
            && others.Count(center => center.X > corner.End.X && center.Y > corner.End.Y) == 1;
    }

    // Diz se as áreas formam um L: uma coluna, e uma fileira que sai da base dela para a direita, sem nenhuma sobrando
    private static bool IsL(List<Rect2> areas)
    {
        Rect2 corner = areas.MaxBy(area => area.End.Y - area.Position.X);
        List<Rect2> others = areas.Where(area => area != corner).ToList();
        int above = others.Count(area => IsBetween(area.GetCenter().X, corner.Position.X, corner.End.X) && area.End.Y < corner.GetCenter().Y);
        int beside = others.Count(area => IsBetween(area.GetCenter().Y, corner.Position.Y, corner.End.Y) && area.Position.X > corner.GetCenter().X);
        return above >= MinHeight - 1 && beside >= MinBeside && above + beside == others.Count;
    }

    // Diz se um valor está entre outros dois
    private static bool IsBetween(float value, float start, float end)
    {
        return value > start && value < end;
    }
}
