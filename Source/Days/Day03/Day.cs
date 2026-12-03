using System.Numerics;
using System.Xml.Serialization;

namespace Day03;


class Day : BaseDay {

    public override string Run(int part, string rawData) {
        int count = 0;
        var map = rawData.Lines().Select(x=>x.ToCharArray()).ToArray();
        for(int y=0; y< map.Length ; y++)
        {
            var row = map[y];
            for(int x=0; x< row.Length; x++)
            {
                if(row[x] == '#')
                {
                    int X=x+1;
                    while (X < row.Length && (X-x) < (map.Length-y))
                    {
                        if(row[X]=='#' && map[y+(X-x)][X] == '#' && map[y+(X-x)][x] == '#')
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
