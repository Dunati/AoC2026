namespace Day01;


class Day : BaseDay
{
    PriorityQueue<int, int> q = new PriorityQueue<int, int>();

    public override string Run(int part, string rawData)
    {

        int[] frequencies = new int[1000];
        foreach (int i in rawData.ToInts())
        {
            frequencies[i]++;
        }

        const int limit = 3;

        if (part == 1)
        {
            for (int i = 0; i < limit; i++)
            {
                q.Enqueue(i, frequencies[i]);
            }
            int max = frequencies[q.Peek()];
            for (int i = limit; i < frequencies.Length; i++)
            {
                int f = frequencies[i];
                if (f > max)
                {
                    q.DequeueEnqueue(i, f);
                    max = frequencies[q.Peek()];
                }
            }
        }
        else
        {
            int start = 0;
            while (q.Count < limit)
            {
                int f = frequencies[start++];
                if (f > 0)
                {
                    q.Enqueue(start - 1, -f);
                }
            }

            for (int i = start; i < frequencies.Length; i++)
            {
                int f = frequencies[i];
                if (f != 0 && -f > -frequencies[q.Peek()])
                {
                    q.DequeueEnqueue(i, -f);
                }
            }
            //1271160 too low
        }

        Int64 mult = 1;
        while (q.Count > 0)
        {
            mult *= q.Dequeue();
        }
        return mult.ToString();
    }

    //1060500 too low
}
