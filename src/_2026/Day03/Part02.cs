namespace _2026.Day03;

public class Part02 : PuzzleSolver<long>
{
    protected override long InternalSolve()
    {
        var points = input
            .ToGrid()
            .Where(p => p.Value == '#')
            .Select(p => p.Index)
            .ToList();

        var hash = points.ToHashSet();

        var squares = 0;

        for (int p1i = 0; p1i < points.Count; ++p1i)
        {
            for (int p2i = p1i + 1; p2i < points.Count; ++p2i)
            {
                var p1 = points[p1i];
                var p2 = points[p2i];
                
                var dx = p1.X - p2.X;
                var dy = p1.Y - p2.Y;
                
                var p3 = new Point(p1.X - dy, p1.Y + dx);
                var p4 = new Point(p2.X - dy, p2.Y + dx);

                if (hash.Contains(p3) && hash.Contains(p4))
                {
                    squares++;
                }
            }
        }

        return squares / 2;
    }
}