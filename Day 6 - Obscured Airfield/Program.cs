using System.Numerics;

namespace ObscuredAirfield;

class Program
{
    static void Main(string[] args)
    {
        var input = File.ReadAllLines("input.txt");
        var instructions = ParseInput(input);
        var center = FindCenter(instructions);

        Console.WriteLine($"Part 1: Center {center}");

        var coord = FindCoordinatesOf(2026, instructions);
        Console.WriteLine($"Part 2: 2026 is at ({coord.X},{coord.Y})");
    }

    static Dictionary<int, HashSet<int>> ParseInput(string[] input)
    {
        var instructions = new Dictionary<int, HashSet<int>>();
        foreach (var line in input)
        {
            var parts = line.Split("-");

            var mainLightID = int.Parse(parts[0]);

            var subIds = parts[1].Split(",").Select(s => int.Parse(s));

            foreach (var subid in subIds)
            {
                if (instructions.ContainsKey(mainLightID)) instructions[mainLightID].Add(subid);
                else instructions.Add(mainLightID, new HashSet<int> { subid });

                if (instructions.ContainsKey(subid)) instructions[subid].Add(mainLightID);
                else instructions.Add(subid, new HashSet<int> { mainLightID });
            }
        }

        return instructions;
    }

    static int FindCenter(Dictionary<int, HashSet<int>> instructions)
    {
        //FInd the outside row
        var currentRow = instructions.Where(c => c.Value.Count == 2 || c.Value.Count == 3).Select(s => s.Key).ToArray();
        var visited = new HashSet<int>();
        visited.UnionWith(currentRow);
        while (currentRow.Length > 1)
        {
            var nextRow = currentRow.SelectMany(s => instructions[s]).Except(visited).ToArray();
            visited.UnionWith(nextRow);
            currentRow = nextRow;
        }
        return currentRow[0];
    }

    static Vector2 FindCoordinatesOf(int target, Dictionary<int, HashSet<int>> instructions)
    {
        var corners = instructions.Where(c => c.Value.Count == 2).Select(c => c.Key).ToArray();
        var c1 = corners.First();
        var c1Distances = GetDistances(c1, instructions);

        var c2 = corners.OrderBy(c => c1Distances[c]).Skip(1).First();
        var c2Distances = GetDistances(c2, instructions);

        var width = c1Distances[c2];

        var relativeTarget = new Vector2((c1Distances[target] - c2Distances[target] + width) / 2,
            (c1Distances[target] + c2Distances[target] - width) / 2);

        var relative1 = new Vector2((c1Distances[1] - c2Distances[1] + width) / 2,
            (c1Distances[1] + c2Distances[1] - width) / 2);

        var relative2 = new Vector2((c1Distances[2] - c2Distances[2] + width) / 2,
        (c1Distances[2] + c2Distances[2] - width) / 2);

        var relative3 = new Vector2((c1Distances[3] - c2Distances[3] + width) / 2,
        (c1Distances[3] + c2Distances[3] - width) / 2);

        var actual1 = new Vector2(47, 30);
        var actual2 = new Vector2(29, 59);
        var actual3 = new Vector2(56, 35);

        var relative12 = relative2 - relative1;
        var relative13 = relative3 - relative1;

        var actual12 = actual2 - actual1;
        var actual13 = actual3 - actual1;

        float determinate = relative12.X * relative13.Y - relative13.X * relative12.Y;

        var xDir = (actual12 * relative13.Y - actual13 * relative12.Y) / determinate;
        var yDir = (actual13 * relative12.X - actual12 * relative13.X) / determinate;

        var offset = relativeTarget - relative1;

        var acutualTarget = actual1 + offset.X * xDir + offset.Y * yDir;
        return acutualTarget;
    }

    static Dictionary<int, int> GetDistances(int start, Dictionary<int, HashSet<int>> instructions)
    {
        var distances = new Dictionary<int, int>();
        var currentDistance = 0;
        var visited = new HashSet<int>();
        var toVisit = new HashSet<int>();
        var toVisitNext = new HashSet<int>();

        distances.Add(start, currentDistance);
        toVisit.UnionWith(instructions[start]);
        visited.Add(start);

        while (toVisit.Count() > 0)
        {
            foreach (var p in toVisit)
            {
                distances.Add(p, currentDistance);
                toVisitNext.UnionWith(instructions[p]);
                visited.Add(p);
            }
            currentDistance++;
            toVisit = toVisitNext.Except(visited).ToHashSet<int>();
            toVisitNext.Clear();
        }
        return distances;
    }
}