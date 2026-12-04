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
            int min_len = 0;
            int[] frequency = new int[6];
            for (int i = line.Length - 1; i >= 0; i--)
            {
                switch (line[i])
                {
                    case 'r':
                        if (frequency[0] == 0)
                        {
                            min_len++;
                        }
                        frequency[0]++;
                        break;
                    case 'o':
                        if (frequency[1] == 0)
                        {
                            min_len++;
                        }
                        frequency[1]++;
                        break;
                    case 'y':
                        if (frequency[2] == 0)
                        {
                            min_len++;
                        }
                        frequency[2]++;
                        break;
                    case 'g':
                        if (frequency[3] == 0)
                        {
                            min_len++;
                        }
                        frequency[3]++;
                        break;
                    case 'b':
                        if (frequency[4] == 0)
                        {
                            min_len++;
                        }
                        frequency[4]++;
                        break;
                    case 'v':
                        if (frequency[5] == 0)
                        {
                            min_len++;
                        }
                        frequency[5]++;
                        break;
                }
            }

            min_len = Line(line, min_len);
            sum += (min_len > 0 ? min_len : 1);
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
                }
            }
        }

        return min_len;
    }
}
