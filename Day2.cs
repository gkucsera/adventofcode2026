#!/usr/bin/env dotnet

using System.Diagnostics;
using System.Text;

Console.WriteLine("Day 2");

var input = File.ReadAllText("Inputs/day2.txt");
var timer = new Stopwatch();
timer.Start();

var pattern = "roygbv".ToCharArray();
var position = 0;
var result = 0;

foreach (var next in input)
{
    var firstStep = true;
    while (next != pattern[position] || firstStep)
    {
        position++;
        result++;
        if (position == pattern.Length)
        {
            position = 0;
        }

        firstStep = false;
    }
}

timer.Stop();
Console.WriteLine($"Day 2 part 1: {result}, {timer.ElapsedMilliseconds} ms");
timer.Reset();
timer.Start();

position = 0;
result = 0;

var stringBuilder = new StringBuilder();

var counts = new Dictionary<char, int>();
foreach (var next in input)
{
    counts.TryAdd(next, 0);
    counts[next]++;
}

foreach (var next in "rvbgyo")
{
    if (counts.ContainsKey(next))
    {
        stringBuilder.Append(next, counts[next]);
    }
}

var reordered = stringBuilder.ToString();
foreach (var next in reordered)
{
    var firstStep = true;
    while (next != pattern[position] || firstStep)
    {
        position++;
        result++;
        if (position == pattern.Length)
        {
            position = 0;
        }

        firstStep = false;
    }
}

timer.Stop();
Console.WriteLine($"Day 2 part 2: {result}, {timer.ElapsedMilliseconds} ms");