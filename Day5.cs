#!/usr/bin/env dotnet

using System.Diagnostics;

Console.WriteLine("Day 5");

var operations = File.ReadAllText("Inputs/day5.txt").Split(" ").Select(item => item[1..^1]).Select(ParseOperation).ToArray();
var timer = new Stopwatch();
timer.Start();
var result = new HashSet<int>();

foreach (var operation1 in operations)
{
    foreach (var operation2 in operations)
    {
        foreach (var operation3 in operations)
        {
            var current = 0;
            current = DoOperation(current, operation1);
            current = DoOperation(current, operation2);
            current = DoOperation(current, operation3);
            result.Add(current);
        }
    }
}

timer.Stop();
Console.WriteLine($"Day 5 part 1: {result.Sum()}, {timer.ElapsedMilliseconds} ms");
timer.Reset();
timer.Start();

result.Clear();
var max = 9999;
var cache = new Dictionary<int, HashSet<Operation>>();
var foundAll = false;

cache[0] = [];
foreach (var operation in operations)
{
    result.Add(DoOperation(0, operation, max));
    cache[0].Add(operation);
}

while (!foundAll)
{
    var newResults = new HashSet<int>();
    foreach (var entry in result)
    {
        var currentOperations = cache.TryAdd(entry, []) ? operations : operations.Except(cache[entry]);
        foreach (var currentOperation in currentOperations)
        {
            newResults.Add(DoOperation(entry,  currentOperation, max));
            cache[entry].Add(currentOperation);
        }
    }

    foreach (var newResult in newResults)
    {
        result.Add(newResult);
    }

    if (result.Count == cache.Count && result.All(item => cache[item].Count == operations.Length))
    {
        foundAll = true;
    }
}

Console.WriteLine($"Day 5 part 2: {result.Sum()}, {timer.ElapsedMilliseconds} ms");
return;

int DoOperation(int number, Operation operation, int operationMax = int.MaxValue)
{
    var tempResult = operation.Type switch
    {
        OperationType.Add => number * 10 + operation.A,
        OperationType.Multiply => number * operation.A,
        OperationType.Divide => number / operation.A,
        OperationType.Replace => int.Parse(number.ToString().Replace(operation.A.ToString(), operation.B.ToString())),
        OperationType.Oct => int.Parse(Convert.ToString(number, 8)),
        OperationType.Bksp => number / 10,
        _ => throw new ArgumentOutOfRangeException()
    };
    return tempResult > operationMax ? number : tempResult;
}

Operation ParseOperation(string s)
{
    if (int.TryParse(s, out var number))
        return new Operation(OperationType.Add, number);
    if (s.Contains("*"))
        return new Operation(OperationType.Multiply, int.Parse(s.Replace("*", string.Empty)));
    if (s.Contains("/"))
        return new Operation(OperationType.Divide, int.Parse(s.Replace("/", string.Empty)));
    if (s.Contains("->"))
        return new Operation(OperationType.Replace, int.Parse(s.Split("->")[0]), int.Parse(s.Split("->")[1]));
    if (s == "oct")
        return new Operation(OperationType.Oct);
    if (s == "bksp")
        return new Operation(OperationType.Bksp);

    throw new Exception("Unknown operation type");
}

enum OperationType
{
    Add,
    Multiply,
    Divide,
    Replace,
    Oct,
    Bksp
}

record Operation(OperationType Type, int A = 0, int B = 0);