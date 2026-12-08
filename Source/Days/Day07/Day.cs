using System.Numerics;

namespace Day07;


class Day : BaseDay {


    static Vector2 Parse(string[] p, int a, int b)
    {
        return new Vector2(float.Parse(p[a]), float.Parse(p[b]));
    }

    public override string Run(int part, string rawData) {
        long result = 0;

        Dictionary<string, Vector2> nodes = new();
        Queue<string[]> commands = new Queue<string[]>(
            rawData.Lines().Select(x=>x.Split(" ,".ToCharArray(), StringSplitOptions.RemoveEmptyEntries)));

        while (commands.Count > 1)
        {
            string[] command = commands.Dequeue();
            if(command.Length == 5)
            {
                nodes[command[0]] = Parse(command, 3,4);
            }
            else{
                if (command[4] == "from")
                {
                    if(nodes.TryGetValue(command[5], out var pos))
                    {
                        nodes[command[0]] = Parse(command, 2,3)+pos;
                        if((command[0] == "SHOVEL" && part ==1) || command[0]=="X")
                        {
                            return $"{nodes[command[0]]}";
                        }
                    }
                    else
                    {
                        commands.Enqueue(command);
                    }
                }
                else
                {
                    Debug.Assert(command[4]=="and");
                    if(nodes.TryGetValue(command[3], out var pos1) && nodes.TryGetValue(command[5], out var pos2))
                    {
                        nodes[command[0]]= (pos1+pos2)/2;
                        
                        if((command[0] == "SHOVEL" && part ==1) || command[0]=="X")
                        {
                            return $"{nodes[command[0]]}";
                        }
                    }
                    else
                    {
                        commands.Enqueue(command);
                    }
                }
            }
        }
        return $"{result}";
    }
}
