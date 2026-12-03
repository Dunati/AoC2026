using System.Threading;

namespace Day02;


class Day : BaseDay
{

    public string Part2(string rawData)
    {
        int[] frequency = new int[6];

        foreach (char c in rawData)
        {
            switch (c)
            {
                case 'r':
                    frequency[0]++;
                    break;
                case 'o':
                    frequency[1]++;
                    break;
                case 'y':
                    frequency[2]++;
                    break;
                case 'g':
                    frequency[3]++;
                    break;
                case 'b':
                    frequency[4]++;
                    break;
                case 'v':
                    frequency[5]++;
                    break;
            }
        }

        char[] ch = ['r', 'o', 'y', 'g', 'b', 'v'];
        int total = 0;
        int first = 0;
        total += frequency[first] * 6;

        //  Trace.Write($"\n{new string(Enumerable.Repeat(ch[first], frequency[first]).ToArray())}");


        int dist = 5;
        first += dist;
        while (first > 0)
        {
            first = first % 6;
            if (first == 0)
            {
                break;
            }
            if (frequency[first] > 0)
            {
                total += dist;
                total += (frequency[first] - 1) * 6;

                // Trace.Write($"{new string(Enumerable.Repeat(ch[first], frequency[first]).ToArray())}");
                dist = 5;
                first += dist;
            }
            else
            {
                dist--;
                first--;
            }
        }
        return $"{total}";
    }

    public override string Run(int part, string rawData)
    {
        if (part == 2)
        {
            return Part2(rawData);
        }
        int pos = 0;
        foreach (char c in rawData)
        {
            int s = pos % 6;
            switch (c)
            {
                case 'r':
                    pos += 5 - s + 1;
                    break;
                case 'o':
                    pos += (6 - s) % 6 + 1;
                    break;
                case 'y':
                    pos += (7 - s) % 6 + 1;
                    break;
                case 'g':
                    pos += (8 - s) % 6 + 1;
                    break;
                case 'b':
                    pos += (9 - s) % 6 + 1;
                    break;
                case 'v':
                    pos += (10 - s) % 6 + 1;
                    break;
            }
        }
        //2851 too low
        return pos.ToString();
    }
}
