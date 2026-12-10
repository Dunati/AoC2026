using System.Drawing;
using System.Transactions;

namespace Day06;


class Day : BaseDay
{

    public override string Run(int part, string rawData)
    {
        long result = 0;

        char[] splitChars = "-,".ToCharArray();

        DefaultDictionary<int, HashSet<int>> edges = new();
        HashSet<int> lights = new();

        void addEdges(int a, Span<int> b)
        {
            lights.Add(a);
            Func<HashSet<int>> @default = () => new HashSet<int>();
            var set = edges.Get(a, @default);
            foreach (var bb in b)
            {
                lights.Add(bb);
                set.Add(bb);
                edges.Get(bb, @default).Add(a);
            }
        }


        foreach (var line in rawData.Lines())
        {
            var conn = line.Split(splitChars, StringSplitOptions.RemoveEmptyEntries).Select(x => int.Parse(x)).ToArray();
            addEdges(conn[0], conn[1..]);
        }

        if (part == 2) { return Part2(lights, edges); }

        void removeEdges(int a)
        {
            foreach (var e in edges[a])
            {
                edges[e].Remove(a);
            }
            lights.Remove(a);
        }

        while (lights.Count > 1)
        {
            List<int> remove = new();
            foreach (var l in lights)
            {
                if (edges[l].Count < 4)
                {
                    remove.Add(l);
                }
            }
            foreach (int i in remove)
            {
                removeEdges(i);
            }
        }

        return $"{lights.First()}";
    }

    string Part2(HashSet<int> lights, DefaultDictionary<int, HashSet<int>> edges)
    {
        int corner = 0;
        foreach (var e in lights)
        {
            if (edges[e].Count == 2)
            {
                corner = e;
                break;
            }
        }


        Vector2i pos = (0, 0);

        List<int> nextRow = new();

        int cur = corner;




        if (InTest)
        {
            cur = 4;
        }

        Dictionary<int, int> pathLen = new();
        Queue<(int p, int dist)> q = new();
        q.Enqueue((cur, 0));
        HashSet<int> visited = new([cur]);

        int corner2 = -1;

        int width = 0;

        while (q.Count > 0)
        {
            (int p, int dist) = q.Dequeue();

            pathLen[p] = dist;


            foreach (int e in edges[p])
            {
                if (visited.Add(e))
                {
                    if (corner2 == -1 && edges[e].Count == 2)
                    {
                        corner2 = e;
                        width = dist + 1;
                    }
                    q.Enqueue((e, dist + 1));
                }
            }
        }

        Dictionary<int, int> pathLen2 = new();
        visited.Clear();
        visited.Add(corner2);
        q.Enqueue((corner2, 0));

        while (q.Count > 0)
        {
            (int p, int dist) = q.Dequeue();
            pathLen2[p] = dist;

            foreach (int e in edges[p])
            {
                if (visited.Add(e))
                {
                    q.Enqueue((e, dist + 1));
                }
            }
        }


        Vector2i loc(int p, Mode m, bool mirror = false)
        {
            int dA = pathLen[p];
            int dB = pathLen2[p];

            int x = (dA - dB + width) / 2;
            int y = (dA + dB - width) / 2;
            if (mirror)
            {
                x = width - x;
            }
            switch (m)
            {
                case Mode.Rot1:
                    return new Vector2i(y, width - x);                         //   1,0 0,2 0,0
                case Mode.Rot2:
                    return new Vector2i(width - x, width - y);  //2,1 0,2 2,0  //   0,1 2,2 0,0
                case Mode.Rot3:
                    return new Vector2i(width - y, x);// 1,0 2,2 0,0             //   1,2 2,0 0,2 
                default:
                    return new Vector2i(x, y);                                 //  2,1, 0,0, 2,2
            }
        }

        Trace.WriteLine($"");

        if (InTest)
        {
            Vector2i[] expected = [(11, 20), (10, 22), (12, 20)];

            bool mirror = false;
            Vector2i offset = default;
            Mode rot = default;
            for (int m = 0; m < 2; m++)
            {
                foreach (var e in Enum.GetValues<Mode>())
                {
                    var diffs = Enumerable.Range(1, 3).Select(x => loc(x, e, m != 0) - expected[x - 1]).Distinct().ToArray();
                    if (diffs.Length == 1)
                    {
                        mirror = m != 0;
                        rot = e;
                        offset = diffs[0];
                        break;
                    }

                }
            }

            return $"{loc(7, rot, mirror) - offset}";

        }

        else
        {
            Vector2i[] expected = [(47, 30), (29, 59), (56, 35)];

            for (int m = 0; m < 2; m++)
            {
                foreach (var e in Enum.GetValues<Mode>())
                {
                    var diffs = Enumerable.Range(1, 3).Select(x => loc(x, e, m != 0) - expected[x - 1]).Distinct().ToArray();

                    if (diffs.Length == 1)
                    {
                         return $"{loc(2026, e, m != 0) - diffs[0]}";  //not 40, 12
                    }
                    else { 
                        Trace.WriteLine($"{Enum.GetName<Mode>(e).PadRight(8)} {diffs.Select(x=> x.ToString()).Aggregate((x,y)=>$"{x.PadRight(9)} {y.PadRight(9)}")}");
                     }

                }
            }

            return "not found";

        }


    }


    enum Mode
    {
        Normal,
        Rot1,
        Rot2,
        Rot3,
    };
}
