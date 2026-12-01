Console.WriteLine("");
Console.WriteLine("************************");
Console.WriteLine("Advent of Code Puzzle 1A");
Console.WriteLine("************************");
Console.WriteLine("");

var inputFile = await File.ReadAllLinesAsync("inputs/1a.txt");
var input = new List<string>(inputFile).Select(int.Parse);

Dictionary<int, int> objCounts = [];

foreach(var entry in input)
    objCounts[entry] = objCounts.GetValueOrDefault(entry) + 1;

Console.WriteLine("Totals:");

var orderedObjs = objCounts.OrderByDescending(x => x.Value);

foreach(var obj in orderedObjs)
    Console.WriteLine($"{obj.Key}: {obj.Value}");

Console.WriteLine($"Final code: {orderedObjs.ElementAt(0).Key * orderedObjs.ElementAt(1).Key * orderedObjs.ElementAt(2).Key}");

