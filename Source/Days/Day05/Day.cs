using System.Configuration;
using YamlDotNet.Core.Tokens;

namespace Day05;


class Day : BaseDay
{

    static long replace(long value, int a, int b)
    {
        long result = 0;
        long mult = 1;
        while (value > 0)
        {
            var n = value % 10;
            if (n == a)
            {
                n = b;
            }
            result += n * mult;
            mult *= 10;
            value /= 10;
        }
        return result;
    } 

    static long oct(long value)
    {
        long result = 0;
        long mult = 1;
        while (value > 0)
        {
            var n = value % 8;
            result += n * mult;
            mult *= 10;
            value /= 8;
        }
        return result;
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
                    press[i] = (value) => replace(value, (int)(c1 - '0'), (int)(c2 - '0'));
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
