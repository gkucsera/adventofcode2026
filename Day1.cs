#!/usr/bin/env dotnet

using System.Diagnostics;

Console.WriteLine("Day 1");

var inputs = File.ReadAllLines("Inputs/day1.txt").Select(int.Parse).ToArray();
var timer = new Stopwatch();
timer.Start();

var ids = new Dictionary<int, int>();

foreach (var input in inputs)
{
    ids.TryAdd(input, 0);
    ids[input]++;
}

var result = 1L;

foreach (var id in ids.OrderByDescending(item => item.Value).Take(3))
{
    result *= id.Key;
}

timer.Stop();
Console.WriteLine($"Day 1 part 1: {result}, {timer.ElapsedMilliseconds} ms");
timer.Reset();
timer.Start();

result = 1L;

foreach (var id in ids.OrderBy(item => item.Value).Take(3))
{
    result *= id.Key;
}

timer.Stop();
Console.WriteLine($"Day 1 part 2: {result}, {timer.ElapsedMilliseconds} ms");