using YamlDotNet.Core.Tokens;

namespace Day05;


class Day : BaseDay
{
    static long replace(long value, char a, char b)
    {
        return long.Parse(value.ToString().Replace(a, b));
    }
    static long oct(long value)
    {
        return long.Parse(Convert.ToString(value, 8));
    }

    public override string Run(int part, string rawData)
    {
        long result = 0;

        HashSet<long> found = new();

        string[] buttons = rawData.Split("[] \n".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);

        var press = new Func<long, long>[buttons.Length];

        for (int i = 0; i < buttons.Length; i++)
        {
            var button = buttons[i];
            if (button[0] == '*')
            {
                long arg = button[1] - '0';
                press[i] = (value) => value * arg;
            }
            else if (button[0] == '/')
            {
                long arg = button[1] - '0';
                press[i] = (value) => value / arg;
            }
            else if (button[0] == 'o')
            {
                press[i] = oct;
            }
            else if (button[0] == 'b')
            {
                press[i] = (value) => value / 10;
            }
            else
            {
                if (button.Length > 1)
                {
                    char c1 = button[0];
                    char c2 = button[3];
                    press[i] = (value) => replace(value, c1, c2);
                }
                else
                {
                    long arg = button[0] - '0';
                    press[i] = (value) => value * 10 + arg;
                }
            }
        }


        Queue<(long, long)> pending = new();
        pending.Enqueue((0, 1));
        found.Add(0);

        while (pending.TryDequeue(out var v))
        {
            (long value, long count) = v;
            foreach (var p in press)
            {
                long n = p(value);
                if (n <= 9999 || part == 1)
                {
                    if (found.Add(n))
                    {
                        result += n;
                        if (count < 3 || part == 2)
                        {
                            pending.Enqueue((n, count + 1));
                        }
                    }
                }
            }
        }



        return $"{result}";
    }
}
