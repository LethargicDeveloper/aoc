using MoreLinq.Extensions;

namespace _2026.Day03;

public class Part01 : PuzzleSolver<long>
{
    protected override long InternalSolve()
    {
        var grid = input.ToGrid();

        int squares = 0;

        for (int x = 0; x < grid.Width - 1; ++x)
        {
            for (int y = 0; y < grid.Height - 1; ++y)
            {
                if (grid[x, y] == '.') continue;

                for (int l = 1; l < Math.Min(grid.Width - x, grid.Height - y); ++l)
                {
                    if (grid[x + l, y] == '#' && grid[x, y + l] == '#' && grid[x + l, y + l] == '#')
                    {
                        ++squares;
                    }
                }
            }
        }

        return squares;
    }
}

