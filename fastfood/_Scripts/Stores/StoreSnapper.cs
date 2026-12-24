using Godot;
using System.Collections.Generic;
using System.Linq;

// Contas do encaixe das barracas e dos grupos
public static class StoreSnapper
{
    // Folga nas comparações, em pixels
    private const float Tolerance = 1f;

    // Diz se duas áreas estão encaixadas: encostadas por um lado, e não só pela ponta
    public static bool AreJoined(Rect2 a, Rect2 b)
    {
        Vector2 overlap = GetOverlap(a, b);
        return (Mathf.Abs(overlap.X) <= Tolerance && overlap.Y > Tolerance)
            || (Mathf.Abs(overlap.Y) <= Tolerance && overlap.X > Tolerance);
    }

    // Devolve o ajuste que encaixa a área em um dos alvos. Nulo se não houver
    public static Vector2? FindSnap(Rect2 area, List<Rect2> targets, float distance)
    {
        var snapped = new Rect2(WindowSnapper.Snap(area, targets, distance), area.Size);
        if (!targets.Any(target => AreJoined(target, snapped))) return null;

        return snapped.Position - area.Position;
    }

    // Diz quanto a área entrou na outra, de 0 a 1, em relação à menor das duas
    public static float GetCoverage(Rect2 area, Rect2 other)
    {
        return area.Intersection(other).Area / Mathf.Min(area.Area, other.Area);
    }

    // Procura o lugar livre mais perto, encostado em uma das barracas de um grupo e dentro da tela.
    // Devolve a posição do canto de cima, à esquerda, ou nulo se não houver lugar
    public static Vector2? FindSlot(Rect2 area, List<Rect2> members, List<Rect2> obstacles, Rect2 screen)
    {
        Vector2? best = null;
        foreach (Rect2 member in members)
        {
            // Dos quatro lados, alinhado pelas duas pontas
            float left = member.Position.X - area.Size.X;
            float top = member.Position.Y - area.Size.Y;
            float endX = member.End.X - area.Size.X;
            float endY = member.End.Y - area.Size.Y;
            Vector2[] corners =
            {
                new(member.End.X, member.Position.Y), new(member.End.X, endY),
                new(left, member.Position.Y), new(left, endY),
                new(member.Position.X, member.End.Y), new(endX, member.End.Y),
                new(member.Position.X, top), new(endX, top)
            };

            foreach (Vector2 corner in corners)
            {
                var slot = new Rect2(corner, area.Size);
                if (!screen.Encloses(slot) || CoversAny(slot, members) || CoversAny(slot, obstacles)) continue;

                if (best == null || corner.DistanceTo(area.Position) < best.Value.DistanceTo(area.Position))
                    best = corner;
            }
        }

        return best;
    }

    // Diz se a área fica por cima de alguma das outras
    public static bool CoversAny(Rect2 area, List<Rect2> others)
    {
        return others.Any(other =>
        {
            Vector2 overlap = GetOverlap(area, other);
            return overlap.X > Tolerance && overlap.Y > Tolerance;
        });
    }

    // Quanto duas áreas se cruzam em cada direção. Perto de zero, elas só encostam
    private static Vector2 GetOverlap(Rect2 a, Rect2 b)
    {
        return a.End.Min(b.End) - a.Position.Max(b.Position);
    }
}
