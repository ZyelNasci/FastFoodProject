using Godot;
using System.Collections.Generic;

// Contas de puxar as beiradas de uma janela: encaixa nas vizinhas, para nas do mesmo grupo e respeita o mínimo e a tela
public static class WindowStretcher
{
    // Folga nas comparações, em pixels
    private const float Tolerance = 1f;

    // Move as beiradas pedidas de uma área e devolve a área nova. Primeiro na horizontal, depois na vertical
    public static Rect2 MoveEdges(Rect2 area, Vector2I edges, Vector2 offset, Vector2 minSize, Rect2 limits, List<Rect2> targets, List<Rect2> walls, float distance)
    {
        if (edges.X != 0)
            area = MoveSide(area, edges.X > 0, offset.X, minSize.X, limits, targets, walls, distance);

        if (edges.Y != 0)
        {
            area = Transpose(MoveSide(Transpose(area), edges.Y > 0, offset.Y, minSize.Y, Transpose(limits),
                targets.ConvertAll(Transpose), walls.ConvertAll(Transpose), distance));
        }

        return area;
    }

    // Move a beirada da direita (isEnd) ou da esquerda
    private static Rect2 MoveSide(Rect2 area, bool isEnd, float offset, float minSize, Rect2 limits, List<Rect2> targets, List<Rect2> walls, float distance)
    {
        float edge = (isEnd ? area.End.X : area.Position.X) + offset;
        edge += WindowSnapper.GetEdgeSnap(area, edge, isEnd, targets, distance);

        foreach (Rect2 wall in walls)
        {
            // Só segura quem está na mesma altura e do lado para onde a beirada cresce
            float shared = Mathf.Min(area.End.Y, wall.End.Y) - Mathf.Max(area.Position.Y, wall.Position.Y);
            if (shared <= Tolerance) continue;

            if (isEnd && wall.Position.X >= area.End.X - Tolerance)
                edge = Mathf.Min(edge, wall.Position.X);
            else if (!isEnd && wall.End.X <= area.Position.X + Tolerance)
                edge = Mathf.Max(edge, wall.End.X);
        }

        if (isEnd)
        {
            edge = Mathf.Round(Mathf.Max(Mathf.Min(edge, limits.End.X), area.Position.X + minSize));
            return new Rect2(area.Position, new Vector2(edge - area.Position.X, area.Size.Y));
        }

        edge = Mathf.Round(Mathf.Min(Mathf.Max(edge, limits.Position.X), area.End.X - minSize));
        return new Rect2(edge, area.Position.Y, area.End.X - edge, area.Size.Y);
    }

    // Troca a horizontal pela vertical, para a mesma conta servir para as duas
    private static Rect2 Transpose(Rect2 area)
    {
        return new Rect2(area.Position.Y, area.Position.X, area.Size.Y, area.Size.X);
    }
}
