var input = await File.ReadAllTextAsync("input.txt");
var values = input.Split("\n").Where(x=> !string.IsNullOrEmpty(x)).Select(int.Parse).ToList();

Dictionary<int, int> occurrences = [];

foreach(var v in values)
{
    occurrences.TryAdd(v, 0);
    occurrences[v]++;
}

var sortedValues = values.Distinct().ToList();
sortedValues.Sort((a, b) => occurrences[b] - occurrences[a]);

Console.WriteLine($"Most occurring values: {sortedValues[0]}, {sortedValues[1]}, {sortedValues[2]}");
Console.WriteLine($"Multiply: {sortedValues[0]*sortedValues[1]*sortedValues[2]}");