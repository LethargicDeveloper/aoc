using MoreLinq.Extensions;

namespace _2026.Day01;

public class Part02 : PuzzleSolver<long>
{
    protected override long InternalSolve()
    {
        return input
            .SplitLines()
            .Select(long.Parse)
            .GroupBy()
            .OrderBy(g => g.Count())
            .Take(3)
            .Select(g => g.Key)
            .Product();
    }
}