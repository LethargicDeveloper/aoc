using System.Runtime.InteropServices.JavaScript;
using MoreLinq.Extensions;

namespace _2026.Day02;

public class Part02 : PuzzleSolver<long>
{
    protected override long InternalSolve()
    {
        var lookup = "rvbgyo".WithIndex().ToDictionary(k => k.Value, v => v.Index);

        var path = input
            .OrderByDescending(i => 6 - lookup[i])
            .ToList();

        return path
            .WithIndex()
            .Skip(1)
            .Select(v => 6 - (lookup[v.Value] - lookup[path[v.Index - 1]]))
            .Sum() + 6;
    }
}