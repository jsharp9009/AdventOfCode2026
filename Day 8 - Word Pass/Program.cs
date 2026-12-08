using System.Text;

namespace WordPass;

class Program
{
    static void Main(string[] args)
    {
        var input = File.ReadAllLines("input.txt");
        (string seed, int start, int length) = ParseInput(input);

        var password = FindPassword(seed, start, length);
        Console.WriteLine($"Part 1: Password is {password}");

        StringBuilder sb = new StringBuilder();
        var expandedStart = start + 100000000000000L;
        for (long i = expandedStart; i < expandedStart + length; i++)
        {
            sb.Append(seed[(int)FindCharAt(i - 1, seed.Length)]);
        }

        Console.WriteLine($"Part 2: Password is {sb.ToString()}");
    }

    static (string seed, int start, int length) ParseInput(string[] input)
    {
        string seed = "";
        int start = 0;
        int length = 0;

        for (int i = 0; i < 3; i++)
        {
            switch (i)
            {
                case 0:
                    seed = new string(input[i].Skip(6).ToArray());
                    break;
                case 1:
                    start = int.Parse(input[i].Skip(15).ToArray());
                    break;
                case 2:
                    length = int.Parse(input[i].Skip(17).ToArray());
                    break;
            }
        }

        return (seed, start, length);
    }

    static string FindPassword(string seed, int start, int length)
    {
        List<char> expanded = new List<char>(seed);
        int count = 0;
        while (expanded.Count < start + length)
        {
            count++;
            var toAdd = expanded.Skip(count - 1).Take(count);
            expanded.AddRange(toAdd.Reverse());
        }

        return new string(expanded.Skip(start - 1).Take(length).ToArray());
    }


    static long FindCharAt(long charPos, int seedLength)
    {
        if (charPos < seedLength)
            return charPos;

        long iteration = FindIteration(charPos, seedLength);

        long offset = charPos - seedLength
                   - (iteration - 1) * iteration / 2;

        long previousPosition = 2 * iteration - 2 - offset;

        return FindCharAt(previousPosition, seedLength);
    }


    static long FindIteration(long charPos, int seedLength)
    {
        if (charPos < seedLength) return 0;
        long offset = charPos - seedLength;
        return (long)Math.Floor((1 + Math.Sqrt(1 + 8.0 * offset)) / 2);
    }
}