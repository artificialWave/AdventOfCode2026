using Day2;

var input = await File.ReadAllTextAsync("input.txt");
char[] actions = [.. input];


Console.WriteLine($"Final position 1: {Robot.PerformActions(actions)}");
Console.WriteLine($"Final position 2: {Robot.RearrangeAndPerformActions(actions)}");
