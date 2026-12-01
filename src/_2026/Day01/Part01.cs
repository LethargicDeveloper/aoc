using MoreLinq.Extensions;

namespace _2026.Day01;

public class Part01 : PuzzleSolver<long>
{
    protected override long InternalSolve()
    {
        return input
            .SplitLines()
            .Select(long.Parse)
            .GroupBy()
            .OrderByDescending(g => g.Count())
            .Take(3)
            .Select(g => g.Key)
            .Product();
    }
}

