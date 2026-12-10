namespace PeacefulParlor;

class Program
{
    static Dictionary<Direction, char> pipesByDirection = new Dictionary<Direction, char>
    {
        {Direction.UP | Direction.DOWN, '|'},
        {Direction.UP | Direction.LEFT, 'J'},
        {Direction.UP | Direction.RIGHT, 'L'},
        {Direction.DOWN | Direction.LEFT, '7'},
        {Direction.DOWN | Direction.RIGHT, 'F'},
        {Direction.LEFT | Direction.RIGHT, '-'},
    };

    static Dictionary<char, Direction> directionsByPipe = new Dictionary<char, Direction>
    {
        ['|'] = Direction.UP | Direction.DOWN,
        ['-'] = Direction.LEFT | Direction.RIGHT,
        ['F'] = Direction.RIGHT | Direction.DOWN,
        ['7'] = Direction.LEFT | Direction.DOWN,
        ['L'] = Direction.UP | Direction.RIGHT,
        ['J'] = Direction.UP | Direction.LEFT,
        ['.'] = Direction.UP | Direction.DOWN | Direction.LEFT | Direction.RIGHT,
        ['#'] = Direction.None
    };

    static Dictionary<char, int> printTimes = new Dictionary<char, int>
    {
        {'.', 0},
        {'#', 0},
        {'|', 2},
        {'-', 3},
        {'F', 5},
        {'7', 7},
        {'L', 11},
        {'J', 13},
    };

    static Dictionary<Direction, Direction> opposite = new Dictionary<Direction, Direction>()
    {
        {Direction.UP, Direction.DOWN},
        {Direction.DOWN, Direction.UP},
        {Direction.LEFT, Direction.RIGHT},
        {Direction.RIGHT, Direction.LEFT}
    };

    static Dictionary<Point, Direction> movements = new Dictionary<Point, Direction>()
    {
        {new Point(0, 1), Direction.DOWN},
          {new Point(0, -1), Direction.UP},
          {new Point(1, 0), Direction.RIGHT},
          {new Point(-1, 0), Direction.LEFT}
    };

    static void Main(string[] args)
    {
        var input = File.ReadAllLines("input.txt");
        var map = ParseInput(input);

        //Fix Corners
        map[0, 0] = 'F';
        map[0, input.Length - 1] = '7';
        map[input[0].Length - 1, 0] = 'L';
        map[input[0].Length - 1, input[0].Length - 1] = 'J';


        map = Deduce(map);
        //PrintMap(map);
        var score = GetMapScore(map);

        Console.WriteLine("Part 1 Score: " + score);

        SolveCircut(map);
        score = GetMapScore(map);
        // PrintMap(map);
        Console.WriteLine("Part 2 Score: " + score);
    }

    static long GetMapScore(char[,] map)
    {
        long score = 0;
        for (int y = 0; y < map.GetLength(0); y++)
        {
            for (int x = 0; x < map.GetLength(1); x++)
            {
                score += (1 + y + (x * 1000L)) * printTimes[map[y, x]];
            }
        }
        return score;
    }

    static void PrintMap(char[,] map)
    {
        for (int y = 0; y < map.GetLength(0); y++)
        {
            for (int x = 0; x < map.GetLength(1); x++)
            {
                Console.Write(map[y, x]);
            }
            Console.WriteLine();
        }
        Console.WriteLine();
    }

    static char[,] Deduce(char[,] map)
    {
        var changed = true;
        var maxX = map.GetLength(1);
        var maxY = map.GetLength(0);
        while (changed)
        {
            changed = false;
            for (int y = 0; y < map.GetLength(0); y++)
            {
                for (int x = 0; x < map.GetLength(1); x++)
                {
                    if (map[y, x] != '.') continue;
                    var requirements = new List<Direction>();
                    var canMoveTo = new List<Direction>();

                    foreach (var movement in movements)
                    {
                        var newY = y + movement.Key.y;
                        var newX = x + movement.Key.x;

                        if (newY < 0 || newY >= maxY || newX < 0 || newX >= maxX) continue;

                        var upChar = map[newY, newX];
                        if (directionsByPipe[upChar].HasFlag(opposite[movement.Value]))
                        {
                            canMoveTo.Add(movement.Value);
                            if (upChar != '.')
                                requirements.Add(movement.Value);
                        }
                    }

                    if (requirements.Count == 2)
                    {
                        var req = requirements[0] | requirements[1];
                        if (pipesByDirection.ContainsKey(req) && map[y, x] != pipesByDirection[req])
                        {
                            map[y, x] = pipesByDirection[req];
                            changed = true;
                        }
                    }

                    if (canMoveTo.Count == 2)
                    {
                        var req = canMoveTo[0] | canMoveTo[1];
                        if (pipesByDirection.ContainsKey(req) && map[y, x] != pipesByDirection[req])
                        {
                            map[y, x] = pipesByDirection[req];
                            changed = true;
                        }
                    }
                }
            }
        }
        return map;
    }

    static void SolveCircut(char[,] map)
    {
        int[,] nodesAt = new int[map.GetLength(0), map.GetLength(1)];
        var nodes = BuildNodes(map, out nodesAt);
        var edges = BuildEdges(map, nodesAt, nodes);
        EdgeState[] edgeStates = new EdgeState[edges.Count];
        var adjacency = BuildAdjacency(nodes.Count(), edges);
        Propagate(nodes.Count, edges, adjacency, edgeStates);

        var uf = BuildUnionFind(nodes.Count, edges, edgeStates);

        int sameComponent = 0;
        int differentComponents = 0;

        for (int i = 0; i < edges.Count; i++)
        {
            if (edgeStates[i] != EdgeState.Unknown)
                continue;

            if (uf.Find(edges[i].A) == uf.Find(edges[i].B))
                sameComponent++;
            else
                differentComponents++;
        }

        ReconstructMap(map, edges, edgeStates, nodes);
    }

    static List<(int x, int y, Direction directions)> BuildNodes(
    char[,] map,
    out int[,] nodeAt)
    {
        int maxX = map.GetLength(1);
        int maxY = map.GetLength(0);

        nodeAt = new int[maxY, maxX];

        for (int y = 0; y < maxY; y++)
            for (int x = 0; x < maxX; x++)
                nodeAt[y, x] = -1;

        var nodes = new List<(int x, int y, Direction directions)>();

        for (int y = 0; y < maxY; y++)
        {
            for (int x = 0; x < maxX; x++)
            {
                if (map[y, x] == '#')
                    continue;

                int id = nodes.Count;

                nodeAt[y, x] = id;

                nodes.Add((
                    x,
                    y,
                    directionsByPipe[map[y, x]]
                ));
            }
        }

        return nodes;
    }

    static List<Edge> BuildEdges(
    char[,] map,
    int[,] nodeAt,
    List<(int x, int y, Direction directions)> nodes)
    {
        int maxX = map.GetLength(1);
        int maxY = map.GetLength(0);

        var edges = new List<Edge>();

        var directions = new[]
        {
        (dx: 1, dy: 0, direction: Direction.RIGHT),
        (dx: 0, dy: 1, direction: Direction.DOWN)
    };

        foreach (var node in nodes)
        {
            foreach (var movement in directions)
            {
                int nx = node.x + movement.dx;
                int ny = node.y + movement.dy;

                if (nx >= maxX || ny >= maxY)
                    continue;

                int neighborId = nodeAt[ny, nx];

                if (neighborId == -1)
                    continue;

                var neighbor = nodes[neighborId];

                if (!node.directions.HasFlag(movement.direction))
                    continue;

                if (!neighbor.directions.HasFlag(opposite[movement.direction]))
                    continue;

                edges.Add(new Edge(
                    nodeAt[node.y, node.x],
                    neighborId,
                    movement.direction
                ));
            }
        }

        return edges;
    }

    static List<int>[] BuildAdjacency(
        int nodeCount,
        List<Edge> edges)
    {
        var adjacency = new List<int>[nodeCount];

        for (int i = 0; i < nodeCount; i++)
            adjacency[i] = new List<int>();

        for (int i = 0; i < edges.Count; i++)
        {
            adjacency[edges[i].A].Add(i);
            adjacency[edges[i].B].Add(i);
        }

        return adjacency;
    }

    static bool Propagate(
    int nodeCount,
    List<Edge> edges,
    List<int>[] adjacency,
    EdgeState[] states)
    {
        bool changed;

        do
        {
            changed = false;

            for (int node = 0; node < adjacency.Length; node++)
            {
                int selected = 0;
                int unknown = 0;

                foreach (int edgeId in adjacency[node])
                {
                    if (states[edgeId] == EdgeState.Selected)
                        selected++;

                    if (states[edgeId] == EdgeState.Unknown)
                        unknown++;
                }

                if (selected > 2 || selected + unknown < 2)
                    return false;

                if (selected == 2)
                {
                    foreach (int edgeId in adjacency[node])
                    {
                        if (states[edgeId] == EdgeState.Unknown)
                        {
                            states[edgeId] = EdgeState.Rejected;
                            changed = true;
                        }
                    }
                }
                else if (selected + unknown == 2)
                {
                    foreach (int edgeId in adjacency[node])
                    {
                        if (states[edgeId] == EdgeState.Unknown)
                        {
                            states[edgeId] = EdgeState.Selected;
                            changed = true;
                        }
                    }
                }
            }
            int rejectedBefore = states.Count(s => s == EdgeState.Rejected);

            RejectPrematureCycles(nodeCount, edges, states);

            if (states.Count(s => s == EdgeState.Rejected) > rejectedBefore)
                changed = true;

        } while (changed);

        return true;
    }

    static UnionFind BuildUnionFind(
    int nodeCount,
    List<Edge> edges,
    EdgeState[] states)
    {
        var uf = new UnionFind(nodeCount);

        for (int i = 0; i < edges.Count; i++)
        {
            if (states[i] == EdgeState.Selected)
                uf.Union(edges[i].A, edges[i].B);
        }

        return uf;
    }

    static bool RejectPrematureCycles(
        int nodeCount,
        List<Edge> edges,
        EdgeState[] states)
    {
        var uf = BuildUnionFind(nodeCount, edges, states);

        for (int i = 0; i < edges.Count; i++)
        {
            if (states[i] != EdgeState.Unknown)
                continue;

            var edge = edges[i];

            if (uf.Find(edge.A) == uf.Find(edge.B))
            {
                states[i] = EdgeState.Rejected;
            }
        }

        return true;
    }

    static void ReconstructMap(
    char[,] map,
    List<Edge> edges,
    EdgeState[] states,
    List<(int x, int y, Direction directions)> nodes)
    {
        var connections = new Direction[nodes.Count];

        for (int i = 0; i < edges.Count; i++)
        {
            if (states[i] != EdgeState.Selected)
                continue;

            var edge = edges[i];

            connections[edge.A] |= edge.DirectionFromA;
            connections[edge.B] |= opposite[edge.DirectionFromA];
        }

        for (int i = 0; i < nodes.Count; i++)
        {
            var node = nodes[i];
            map[node.y, node.x] = pipesByDirection[connections[i]];
        }
    }

    static char[,] ParseInput(string[] input)
    {
        var map = new char[input[0].Length, input.Length];
        for (int y = 0; y < input.Length; y++)
        {
            for (int x = 0; x < input[y].Length; x++)
            {
                map[y, x] = input[y][x];
            }
        }
        return map;
    }
}

[Flags]
public enum Direction
{
    UP = 1,
    DOWN = 2,
    LEFT = 4,
    RIGHT = 8,
    None = 16
}

record Point(int x, int y);
record Edge(int A, int B, Direction DirectionFromA);
enum EdgeState
{
    Unknown,
    Selected,
    Rejected
}

class UnionFind
{
    int[] parent;
    int[] rank;

    public UnionFind(int count)
    {
        parent = Enumerable.Range(0, count).ToArray();
        rank = new int[count];
    }

    public int Find(int x)
    {
        if (parent[x] != x)
            parent[x] = Find(parent[x]);

        return parent[x];
    }

    public bool Union(int a, int b)
    {
        a = Find(a);
        b = Find(b);

        if (a == b)
            return false;

        if (rank[a] < rank[b])
            (a, b) = (b, a);

        parent[b] = a;

        if (rank[a] == rank[b])
            rank[a]++;

        return true;
    }
}