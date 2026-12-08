using System.Drawing;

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

        void removeEdges(int a)
        {
            foreach (var e in edges[a])
            {
                edges[e].Remove(a);
            }
            lights.Remove(a);
        }


        Point cornerPos = new Point(0, 0);

//
// Point p1=default;
// Point p2=default;
// Point p3=default;
// Point p2026=default;
// while (true)
// {
//     var connected = edges[corner];
//
//     int nextCorner = connected.First();
//     int right = connected.Skip(1).First();
//
//     removeEdges(corner);
//
//
//     Point nextPos = cornerPos+new Size(0,1);
//     int right = edges[corner].Skip(1).First();
//
// }
//
        return $"{corner}";
    }
}
