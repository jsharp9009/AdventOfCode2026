using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;

namespace LavaFlows;

class Program
{
    static void Main(string[] args)
    {
        var input = File.ReadAllLines("input.txt");
        var map = ParseInput(input);

        var shovel = GetCoordinates("SHOVEL", map, []);
        Console.WriteLine($"Part 1: Shovel at ({shovel.x},{shovel.y})");

        var xLocation = FindCoordinateGuassian("X", map);
        Console.WriteLine($"Part 2: X at ({xLocation.x},{xLocation.y})");
    }

    static Dictionary<string, List<object>> ParseInput(string[] input)
    {
        Dictionary<string, List<object>> map = new Dictionary<string, List<object>>();
        foreach (var line in input)
        {
            if (line.Contains(" is at "))
            {
                var parts = line.Split(" is at ");
                var coords = parts[1].Split(',');
                if (map.ContainsKey(parts[0])) map[parts[0]].Add(new Point(int.Parse(coords[0]), int.Parse(coords[1])));
                else map.Add(parts[0], new List<Object> { new Point(int.Parse(coords[0]), int.Parse(coords[1])) });
            }
            else if (line.Contains("from"))
            {
                var parts = line.Split(" is ");
                var parts2 = parts[1].Split(" from ");
                var coords = parts2[0].Split(',');
                if (map.ContainsKey(parts[0])) map[parts[0]].Add(new Offset(int.Parse(coords[0]), int.Parse(coords[1]), parts2[1]));
                else map.Add(parts[0], new List<object> { new Offset(int.Parse(coords[0]), int.Parse(coords[1]), parts2[1]) });
            }
            else if (line.Contains("between"))
            {
                var parts = line.Split(" is between ");
                var adj = parts[1].Split(" and ");
                if (map.ContainsKey(parts[0])) map[parts[0]].Add(new Between(adj[0], adj[1]));
                else map.Add(parts[0], new List<object> { new Between(adj[0], adj[1]) });
            }
            else
            {
                throw new ArgumentException("Bad Command: " + line);
            }
        }
        return map;
    }

    static Point? GetCoordinates(string target, Dictionary<string, List<object>> map, List<string> path)
    {
        if (!map.ContainsKey(target)) return null;
        if (path.Contains(target)) return null;

        var commands = map[target];
        foreach (var cmd in commands)
        {
            if (cmd is Point) return (Point)cmd;

            if (cmd is Offset)
            {
                var offset = (Offset)cmd;
                var from = GetCoordinates(offset.refPoint, map, [.. path, target]);
                if (from == null) continue;
                return new Point(offset.xOffset + from.x, offset.yOffset + from.y);
            }

            if (cmd is Between)
            {
                var between = (Between)cmd;
                var p1 = GetCoordinates(between.point1, map, [.. path, target]);
                var p2 = GetCoordinates(between.point2, map, [.. path, target]);
                if (p1 == null || p2 == null) continue;
                return new Point((p1.x + p2.x) / 2, (p1.y + p2.y) / 2);
            }
        }
        return null;
    }

    static Point FindCoordinateGuassian(string target, Dictionary<string, List<object>> map)
    {
        //Gather all possible Keys
        var locationsTemp = new HashSet<string>(map.Keys);
        foreach (var l in map.Values)
        {
            foreach (var c in l)
            {
                switch (c)
                {
                    case Offset offset:
                        locationsTemp.Add(offset.refPoint);
                        break;
                    case Between between:
                        locationsTemp.Add(between.point1);
                        locationsTemp.Add(between.point2);
                        break;
                }
            }
        }
        var locations = locationsTemp.ToList();

        //Generate indexes for all keys
        var indexes = locations.Select((n, i) => (n, i))
            .ToDictionary(x => x.n, x => x.i);

        int variableCount = locations.Count * 2;

        //Generate equations for each
        var equations = BuildEquations(map, indexes);

        // foreach (var e in equations)
        // {
        //     Console.WriteLine(string.Join(", ", e));
        // }

        //Solve the equations using Gaussian transform
        var solved = SolveEquations(equations, variableCount);

        var xIndex = indexes[target] * 2;
        var yIndex = xIndex + 1;

        return new Point((int)Math.Round(solved[xIndex]), (int)Math.Round(solved[yIndex]));
    }

    static List<double[]> BuildEquations(
    Dictionary<string, List<object>> map,
    Dictionary<string, int> indexes)
    {
        int variableCount = indexes.Count * 2;
        List<double[]> equations = new();

        foreach (var (name, commands) in map)
        {
            int xIndex = indexes[name] * 2;
            int yIndex = xIndex + 1;

            foreach (var cmd in commands)
            {
                switch (cmd)
                {
                    case Point p:
                        {
                            double[] rowX = new double[variableCount + 1];
                            double[] rowY = new double[variableCount + 1];

                            rowX[xIndex] = 1;
                            rowX[variableCount] = p.x;

                            rowY[yIndex] = 1;
                            rowY[variableCount] = p.y;

                            equations.Add(rowX);
                            equations.Add(rowY);
                            break;
                        }

                    case Offset offset:
                        {
                            int refX = indexes[offset.refPoint] * 2;
                            int refY = refX + 1;

                            double[] rowX = new double[variableCount + 1];
                            double[] rowY = new double[variableCount + 1];

                            rowX[xIndex] = 1;
                            rowX[refX] -= 1;
                            rowX[variableCount] = offset.xOffset;

                            rowY[yIndex] = 1;
                            rowY[refY] -= 1;
                            rowY[variableCount] = offset.yOffset;

                            equations.Add(rowX);
                            equations.Add(rowY);
                            break;
                        }

                    case Between between:
                        {
                            int p1X = indexes[between.point1] * 2;
                            int p1Y = p1X + 1;

                            int p2X = indexes[between.point2] * 2;
                            int p2Y = p2X + 1;

                            double[] rowX = new double[variableCount + 1];
                            double[] rowY = new double[variableCount + 1];

                            rowX[xIndex] += 2;
                            rowX[p1X] -= 1;
                            rowX[p2X] -= 1;

                            rowY[yIndex] += 2;
                            rowY[p1Y] -= 1;
                            rowY[p2Y] -= 1;

                            equations.Add(rowX);
                            equations.Add(rowY);
                            break;
                        }
                }
            }
        }

        return equations;
    }

    static double[] SolveEquations(List<double[]> equations, int variableCount)
    {
        // Make a copy so we don't modify the original equations.
        double[][] matrix = equations
            .Select(row => (double[])row.Clone())
            .ToArray();

        int rowCount = matrix.Length;
        int pivotRow = 0;

        // Records which row solves each variable.
        int[] pivotRows = Enumerable.Repeat(-1, variableCount).ToArray();

        const double epsilon = 1e-10;

        // Work through each variable column.
        for (int col = 0; col < variableCount && pivotRow < rowCount; col++)
        {
            // Find the row with the largest coefficient in this column.
            int bestRow = pivotRow;

            for (int r = pivotRow + 1; r < rowCount; r++)
            {
                if (Math.Abs(matrix[r][col]) > Math.Abs(matrix[bestRow][col]))
                    bestRow = r;
            }

            // If the entire column is effectively zero, skip it.
            if (Math.Abs(matrix[bestRow][col]) < epsilon)
                continue;

            // Swap the selected row into the pivot position.
            (matrix[pivotRow], matrix[bestRow]) =
                (matrix[bestRow], matrix[pivotRow]);

            // Divide the entire pivot row by its pivot value.
            double pivot = matrix[pivotRow][col];

            for (int c = col; c <= variableCount; c++)
                matrix[pivotRow][c] /= pivot;

            // Eliminate this variable from every other row.
            for (int r = 0; r < rowCount; r++)
            {
                if (r == pivotRow)
                    continue;

                double factor = matrix[r][col];

                if (Math.Abs(factor) < epsilon)
                    continue;

                for (int c = col; c <= variableCount; c++)
                    matrix[r][c] -= factor * matrix[pivotRow][c];
            }

            pivotRows[col] = pivotRow;
            pivotRow++;
        }

        // Check for contradictory equations.
        foreach (var row in matrix)
        {
            bool allZero = true;

            for (int c = 0; c < variableCount; c++)
            {
                if (Math.Abs(row[c]) >= epsilon)
                {
                    allZero = false;
                    break;
                }
            }

            if (allZero && Math.Abs(row[variableCount]) >= epsilon)
                throw new Exception("The equations are inconsistent.");
        }

        // Find variables that don't have pivot columns.
        var freeColumns = Enumerable.Range(0, variableCount)
            .Where(col => pivotRows[col] == -1)
            .ToArray();

        // A variable is only unique if its pivot row doesn't
        // depend on any free variables.
        double[] solution = new double[variableCount];

        for (int col = 0; col < variableCount; col++)
        {
            if (pivotRows[col] == -1)
                continue;

            int row = pivotRows[col];

            bool dependsOnFreeVariable = freeColumns.Any(freeCol =>
                Math.Abs(matrix[row][freeCol]) >= epsilon);

            if (!dependsOnFreeVariable)
                solution[col] = matrix[row][variableCount];
        }

        return solution;
    }
}

record Point(int x, int y);
record Offset(int xOffset, int yOffset, string refPoint);
record Between(string point1, string point2);