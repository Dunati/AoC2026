namespace Day04;


class Day : BaseDay
{

    public override string Run(int part, string rawData)
    {
        Trace.WriteLine("");
        int sum = 0;
        if (part == 1)
        {
            sum = Part1(rawData, sum);
        }
        else
        {
            string line = rawData.Replace("\n", string.Empty);

            sum = Line(line, 8);
            
        }
        return $"{sum}";
    }

    private static int Part1(string rawData, int sum)
    {
        foreach (var line in rawData.Lines())
        {
           sum+= Line(line, 1);
        }

        return sum;
    }

    private static int Line(string line, int min_len)
    {
        for (int i = 0; i < line.Length; i++)
        {
            int first = i;
            char fc = line[first];
            if (fc == '?')
            {
                continue;
            }
            int pos = first % min_len;
            while (pos < line.Length)
            {
                if (line[pos] == '?' || line[pos] == fc)
                {
                    pos += min_len;
                }
                else
                {
                    min_len++;
                    pos = first % min_len;
                    i=-1;
                }
            }
        }

        return min_len;
    }
}
