using Godot;
using System.Collections.Generic;
using System.Linq;

// Contas para arrumar um grupo quando as barracas mudam de tamanho. Trabalha só com áreas de encaixe, e o resultado começa perto do zero:
// quem chama põe o conjunto no lugar certo da tela
public static class StoreArranger
{
    // Folga nas comparações, em pixels
    private const float Tolerance = 1f;

    // Área sem fim, para procurar um lugar sem se preocupar com a tela
    private static readonly Rect2 Anywhere = new(-100000f, -100000f, 200000f, 200000f);

    // Dá um lugar a cada área com o tamanho novo dela, mantendo o desenho do grupo. Se ele não couber no espaço, refaz em fileiras.
    // Devolve nulo se não couber de jeito nenhum
    public static List<Rect2> Arrange(IReadOnlyList<Rect2> current, IReadOnlyList<Vector2> sizes, Vector2 space)
    {
        List<Rect2> kept = KeepShape(current, sizes);
        Vector2 size = GetBounds(kept).Size;
        if (size.X <= space.X && size.Y <= space.Y) return kept;

        List<int> order = GetReadingOrder(current);
        return MakeRows(order, sizes, space) ?? FillCorners(order, sizes, space);
    }

    // Área que cobre todas as outras
    public static Rect2 GetBounds(IEnumerable<Rect2> areas)
    {
        return areas.Aggregate((a, b) => a.Merge(b));
    }

    // Refaz o grupo a partir da primeira barraca, pondo cada uma do mesmo lado da vizinha em que ela já encostava
    private static List<Rect2> KeepShape(IReadOnlyList<Rect2> current, IReadOnlyList<Vector2> sizes)
    {
        List<int> waiting = GetReadingOrder(current);
        var placed = new Dictionary<int, Rect2> { [waiting[0]] = new Rect2(Vector2.Zero, sizes[waiting[0]]) };
        waiting.RemoveAt(0);

        while (waiting.Count > 0)
        {
            (int next, int neighbor) = waiting.SelectMany(index => placed.Keys.Select(other => (index, other)))
                .OrderBy(pair => StoreSnapper.AreJoined(current[pair.index], current[pair.other]) ? 0f : GetDistance(current[pair.index], current[pair.other]))
                .First();

            var area = new Rect2(GetPlace(current[next], current[neighbor], placed[neighbor], sizes[next]), sizes[next]);
            List<Rect2> others = placed.Values.ToList();
            if (StoreSnapper.CoversAny(area, others) || !others.Any(other => StoreSnapper.AreJoined(area, other)))
                area.Position = StoreSnapper.FindSlot(area, others, new List<Rect2>(), Anywhere) ?? area.Position;

            placed[next] = area;
            waiting.Remove(next);
        }

        return Enumerable.Range(0, current.Count).Select(index => placed[index]).ToList();
    }

    // Lugar de uma área em relação à vizinha, que já está no lugar novo
    private static Vector2 GetPlace(Rect2 area, Rect2 neighbor, Rect2 newNeighbor, Vector2 size)
    {
        return new Vector2(
            GetPlace(area.Position.X, area.End.X, neighbor.Position.X, neighbor.End.X, newNeighbor.Position.X, newNeighbor.End.X, size.X),
            GetPlace(area.Position.Y, area.End.Y, neighbor.Position.Y, neighbor.End.Y, newNeighbor.Position.Y, newNeighbor.End.Y, size.Y));
    }

    // Faz a conta numa direção: continua depois ou antes da vizinha, alinhada com uma das pontas, ou com a mesma diferença em proporção
    private static float GetPlace(float start, float end, float otherStart, float otherEnd, float newStart, float newEnd, float size)
    {
        if (start >= otherEnd - Tolerance) return newEnd;
        if (end <= otherStart + Tolerance) return newStart - size;
        if (Mathf.Abs(start - otherStart) <= Tolerance) return newStart;
        if (Mathf.Abs(end - otherEnd) <= Tolerance) return newEnd - size;

        return Mathf.Round(newStart + (start - otherStart) * (newEnd - newStart) / (otherEnd - otherStart));
    }

    // Põe em fileiras, da esquerda para a direita, passando para a de baixo quando a largura acaba. Nulo se não couber
    private static List<Rect2> MakeRows(List<int> order, IReadOnlyList<Vector2> sizes, Vector2 space)
    {
        var areas = new Rect2[sizes.Count];
        Vector2 corner = Vector2.Zero;
        float rowHeight = 0f;
        foreach (int index in order)
        {
            Vector2 size = sizes[index];
            if (corner.X > 0f && corner.X + size.X > space.X)
            {
                corner = new Vector2(0f, corner.Y + rowHeight);
                rowHeight = 0f;
            }

            if (corner.X + size.X > space.X || corner.Y + size.Y > space.Y) return null;

            areas[index] = new Rect2(corner, size);
            corner.X += size.X;
            rowHeight = Mathf.Max(rowHeight, size.Y);
        }

        return areas.ToList();
    }

    // Põe cada uma no lugar livre mais perto do canto de cima, à esquerda, começando pelas mais altas. Muda a ordem, mas aproveita
    // o espaço ao lado de uma janela alta. Nulo se não couber
    private static List<Rect2> FillCorners(List<int> order, IReadOnlyList<Vector2> sizes, Vector2 space)
    {
        var screen = new Rect2(Vector2.Zero, space);
        var placed = new Dictionary<int, Rect2>();
        foreach (int index in order.OrderByDescending(index => sizes[index].Y))
        {
            var area = new Rect2(Vector2.Zero, sizes[index]);
            if (placed.Count > 0)
            {
                Vector2? corner = StoreSnapper.FindSlot(area, placed.Values.ToList(), new List<Rect2>(), screen);
                if (corner == null) return null;

                area.Position = corner.Value;
            }

            if (!screen.Encloses(area)) return null;

            placed[index] = area;
        }

        return Enumerable.Range(0, sizes.Count).Select(index => placed[index]).ToList();
    }

    // Ordem de leitura: de cima para baixo e, na mesma altura, da esquerda para a direita
    private static List<int> GetReadingOrder(IReadOnlyList<Rect2> areas)
    {
        return Enumerable.Range(0, areas.Count).OrderBy(index => Mathf.Round(areas[index].Position.Y)).ThenBy(index => areas[index].Position.X).ToList();
    }

    // Distância entre os meios de duas áreas
    private static float GetDistance(Rect2 a, Rect2 b)
    {
        return a.GetCenter().DistanceTo(b.GetCenter());
    }
}
