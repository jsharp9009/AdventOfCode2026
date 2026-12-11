using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace FoggyForest;

class Program
{
    static Point[] Directions =
    {
        new Point(0, 1),
        new Point(0, -1),
        new Point(-1, 0),
        new Point(1, 0)
    };

    static void Main(string[] args)
    {
        var input = File.ReadAllLines("input.txt");
        var regions = ParseInput(input);
        var score = GetAllRegionScores(regions);
        Console.WriteLine($"Part 1 Score: {score}");

        score = 1;
        foreach (var region in regions)
        {
            score *= FindPathForAll(region);
        }
        Console.WriteLine($"Part 2 Score: {score}");
    }

    static List<Region> ParseInput(string[] input)
    {
        List<Region> regions = new List<Region>();
        HashSet<Point> currentMap = new HashSet<Point>();
        List<Point> robots = new List<Point>();
        List<Point> shelters = new List<Point>();

        for (int y = 0; y < input.Length; y++)
        {
            var line = input[y];
            if (string.IsNullOrEmpty(line))
            {
                regions.Add(new Region(currentMap, robots.ToArray(), shelters.ToArray()));
                currentMap = new HashSet<Point>();
                robots = new List<Point>();
                shelters = new List<Point>();
                continue;
            }

            for (int x = 0; x < line.Length; x++)
            {
                if (line[x] == '@')
                    robots.Add(new Point(x, y));
                else if (line[x] == 'S')
                    shelters.Add(new Point(x, y));

                if (line[x] != '#')
                {
                    currentMap.Add(new Point(x, y));
                }
            }
        }
        regions.Add(new Region(currentMap, robots.ToArray(), shelters.ToArray()));
        return regions;
    }

    static long GetAllRegionScores(List<Region> regions)
    {
        long total = 1;
        foreach (var reg in regions)
        {
            var score = GetRegionScore(reg);
            total *= score;
        }
        return total;
    }

    static int GetRegionScore(Region region)
    {
        var total = 0;
        foreach (var bot in region.robots)
        {
            total += FindPath(region.map, bot, new HashSet<Point>(), 0, region.shelters);
        }
        return total;
    }

    static int FindPath(HashSet<Point> map, Point currentPoint, HashSet<Point> visited, int step, Point[] shelters)
    {
        visited.Add(currentPoint);
        if (shelters.Contains(currentPoint)) return step;
        foreach (var dir in Directions)
        {
            var next = currentPoint + dir;
            if (!map.Contains(next)) continue;
            if (visited.Contains(next)) continue;

            var count = FindPath(map, next, visited, step + 1, shelters);
            if (count > 0) return count;
        }
        visited.Remove(currentPoint);
        return -1;
    }

    static int FindPathForAll(Region region)
    {
        var map = region.map.ToHashSet();

        var distances = region.shelters
            .Select(s => BuildDistances(s, map))
            .ToArray();

        var start = new State(region.robots);

        int startHueristic = Heuristic(start.Robots, distances);

        if (startHueristic == int.MaxValue)
            return -1;

        // Prioritize lower F, then lower H when F is tied.
        var states = new PriorityQueue<State, (int F, int H)>();

        states.Enqueue(start, (startHueristic, startHueristic));

        var shortestLengths = new Dictionary<State, int>
    {
        { start, 0 }
    };

        while (states.TryDequeue(out State currState, out var priority))
        {
            int currentLength = shortestLengths[currState];
            int currentH = Heuristic(currState.Robots, distances);

            // Discard outdated queue entries.
            if (priority.F != currentLength + currentH)
                continue;

            if (currentH == 0)
                return currentLength;

            foreach (var dir in Directions)
            {
                bool moved = false;
                var newBots = new Point[currState.Robots.Length];

                for (int i = 0; i < newBots.Length; i++)
                {
                    var next = currState.Robots[i] + dir;

                    if (map.Contains(next))
                    {
                        newBots[i] = next;
                        moved = true;
                    }
                    else
                    {
                        newBots[i] = currState.Robots[i];
                    }
                }

                if (!moved)
                    continue;

                var nextState = new State(newBots);
                int newLength = currentLength + 1;

                if (shortestLengths.TryGetValue(nextState, out int oldLength))
                {
                    if (oldLength <= newLength)
                        continue;

                    shortestLengths[nextState] = newLength;
                }
                else
                {
                    shortestLengths.Add(nextState, newLength);
                }

                int h = Heuristic(newBots, distances);

                if (h == int.MaxValue)
                    continue;

                states.Enqueue(nextState, (newLength + h, h));
            }
        }

        return -1;
    }

    static int Heuristic(
    Point[] bots,
    Dictionary<Point, int>[] distances)
    {
        int result = 0;

        for (int i = 0; i < bots.Length; i++)
        {
            if (!distances[i].TryGetValue(bots[i], out int distance))
                return int.MaxValue;

            result = Math.Max(result, distance);
        }

        return result;
    }

    static Dictionary<Point, int> BuildDistances(Point shelter, HashSet<Point> map)
    {
        var distances = new Dictionary<Point, int>();
        var queue = new Queue<Point>();

        distances[shelter] = 0;
        queue.Enqueue(shelter);

        while (queue.TryDequeue(out var current))
        {
            foreach (var dir in Directions)
            {
                var next = current + dir;

                if (!map.Contains(next) || distances.ContainsKey(next))
                    continue;

                distances[next] = distances[current] + 1;
                queue.Enqueue(next);
            }
        }

        return distances;
    }

}

record Region(HashSet<Point> map, Point[] robots, Point[] shelters);

record Point(int X, int Y)
{
    public static Point operator +(Point a, Point b)
    {
        return new Point(a.X + b.X, a.Y + b.Y);
    }
}

class State
{
    public Point[] Robots { get; }
    public State(Point[] robots)
    {
        this.Robots = robots;
    }

    public override bool Equals(object? obj)
    {
        if (obj == null || obj is not State) return false;
        return ((State)obj).Robots.SequenceEqual(this.Robots);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();

        foreach (var robot in Robots)
            hash.Add(robot);

        return hash.ToHashCode();
    }
}