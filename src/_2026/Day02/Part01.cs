using MoreLinq.Extensions;

namespace _2026.Day02;

public class Part01 : PuzzleSolver<long>
{
    protected override long InternalSolve()
    {
        var lookup = "roygbvroygbv";

        int dist = 0;
        for (int i = 0; i < input.Length; ++i)
        {
            int start = i > 0 ? lookup.IndexOf(input[i - 1]) : 0;
            int end = lookup.IndexOf(input[i], start + 1);
            dist += end - start;
        }

        return dist;
    }
}

