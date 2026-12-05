using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace RhythmicFactory;

class Program
{

    static void Main(string[] args)
    {
        var input = File.ReadLines("input.txt").First();
        var commands = ParseInput(input);
        var uniqueNumbers = CountUniqueOutcomes(commands, 3);

        Console.WriteLine($"Part 1: {uniqueNumbers.Sum()}");

        uniqueNumbers = PushToTheLimit(commands, 10000);

        Console.WriteLine($"Part 2: {uniqueNumbers.Sum()}");
    }

    static List<int> CountUniqueOutcomes(List<ICommand> commands, int rounds)
    {
        HashSet<int> uniqueNumbers = new HashSet<int>();
        HashSet<int> currentNumbers = [0];
        HashSet<int> nextNumbers = new HashSet<int>();
        
        for(int i = 0; i < rounds; i++)
        {
            foreach(var c in commands)
            {
                foreach(var num in currentNumbers)
                {
                    nextNumbers.Add(c.Run(num));
                }
            }
        
            uniqueNumbers.UnionWith(nextNumbers);
            currentNumbers.Clear();
            currentNumbers.UnionWith(nextNumbers);
            nextNumbers.Clear();
        }

        return uniqueNumbers.ToList();
    }


    static List<int> PushToTheLimit(List<ICommand> commands, int limit)
    {
        HashSet<int> uniqueNumbers = new HashSet<int>();
        HashSet<int> currentNumbers = [0];
        HashSet<int> nextNumbers = new HashSet<int>();
        var startCount = 0;
        var endCount = 1;
        while(endCount > startCount)
        {
            startCount = uniqueNumbers.Count();
            foreach(var c in commands)
            {
                foreach(var num in currentNumbers)
                {
                    var next = c.Run(num);

                    if(next < limit)
                    {
                        nextNumbers.Add(next);   
                    }
                }
            }

            uniqueNumbers.UnionWith(nextNumbers);
            endCount = uniqueNumbers.Count();
            currentNumbers.Clear();
            currentNumbers.UnionWith(nextNumbers);
            nextNumbers.Clear();
        }

        return uniqueNumbers.ToList();
    }

    static List<ICommand> ParseInput(string input)
    {
        var actions = new List<ICommand>();
        var commands = input.Split(' ');

        foreach (var command in commands)
        {
            if (command.Contains('*'))
            {
                var match = Regex.Match(command, "\\d");
                actions.Add(new MultiplyCommand(int.Parse(match.Value)));
            }
            else if (command.Contains('/'))
            {
                var match = Regex.Match(command, "\\d");
                actions.Add(new DivideCommand(int.Parse(match.Value)));
            }
            else if (command.Contains("->"))
            {
                var match = Regex.Matches(command, "\\d");
                actions.Add(new ReplaceCommand(match[0].Value, match[1].Value));
            }
            else if (command.Equals("[oct]"))
            {
                actions.Add(new OctCommand());
            }
            else if (command.Equals("[bksp]"))
            {
                actions.Add(new Backspace());
            }
            else
            {
                var match = Regex.Match(command, "\\d");
                actions.Add(new PushCommand(match.Value));
            }
        }

        return actions;
    }

}

interface ICommand
{
    public int Run(int num);
}

public class PushCommand(string push) : ICommand
{
    public int Run(int num)
    {
        if (num == 0) return int.Parse(push);
        return int.Parse(num.ToString() + push);
    }
}

public class MultiplyCommand(int mult) : ICommand
{
    public int Run(int num)
    {
        return num * mult;
    }
}

public class DivideCommand(int div) : ICommand
{
    public int Run(int num)
    {
        if (num == 0) return 0;
        return num / div;
    }
}

public class ReplaceCommand(string toReplace, string replacement) : ICommand
{
    public int Run(int num)
    {
        return int.Parse(num.ToString().Replace(toReplace, replacement));
    }
}

public class OctCommand() : ICommand
{
    public int Run(int num)
    {
        return int.Parse(Convert.ToString(num, 8));
    }
}

public class Backspace() : ICommand
{
    public int Run(int num)
    {
        if(num < 10) return 0;
        return num / 10;
    }
}