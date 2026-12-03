using System.Drawing;
using System.Numerics;
using System.Xml.Serialization;

namespace Day03;


class Day : BaseDay
{

    public override string Run(int part, string rawData)
    {
        if (part == 1)
            return Part1(rawData);

        var map = new HashSet<Point>();

        int y = 0;
        foreach (var line in rawData.Lines())
        {
            for (int x = 0; x < line.Length; x++)
            {
                if (line[x] == '#')
                {
                    map.Add(new Point(x, y));
                }
            }
            y++;
        }

        int count = 0;

        var trees = map.ToArray();

        for (int i = 0; i < trees.Length - 1; i++)
        {
            Point s = trees[i];
            for (int j = i + 1; j < trees.Length; j++)
            {
                Point s2 = trees[j];
                int dX = s2.X - s.X;
                int dY = s2.Y - s.Y;
                if (dX > 0 && dY >= 0 && 
                    map.Contains(new Point(s2.X - dY, s2.Y + dX)) && 
                    map.Contains(new Point(s.X - dY, s.Y + dX)))
                {

                    count++;
                }
            }
        }

        return $"{count}";
    }

    private static string Part1(string rawData)
    {
        int count = 0;
        var map = rawData.Lines().Select(x => x.ToCharArray()).ToArray();
        for (int y = 0; y < map.Length; y++)
        {
            var row = map[y];
            for (int x = 0; x < row.Length; x++)
            {
                if (row[x] == '#')
                {
                    int X = x + 1;
                    while (X < row.Length && (X - x) < (map.Length - y))
                    {
                        if (row[X] == '#' && map[y + (X - x)][X] == '#' && map[y + (X - x)][x] == '#')
                        {
                            count++;
                        }
                        X++;
                    }
                }
            }
        }

        return $"{count}"; //136 wrong
    }
}
