#!/usr/bin/env dotnet

using System.Diagnostics;

Console.WriteLine("Day 3");

var input = File.ReadAllLines("Inputs/day3.txt").Select(item => item.ToCharArray()).ToArray();
var timer = new Stopwatch();
timer.Start();
var result = 0;

for (var i = 0; i < input.Length; i++)
{
    for (var j = 0; j < input[i].Length; j++)
    {
        if (input[i][j] == '.')
            continue;

        var iDiff = i + 1;
        var jDiff = j + 1;
        while (iDiff < input.Length && jDiff < input[iDiff].Length)
        {
            if (input[iDiff][j] == '#' && input[i][jDiff] == '#' && input[iDiff][jDiff] == '#')
                result++;

            iDiff++;
            jDiff++;
        }
    }
}

timer.Stop();
Console.WriteLine($"Day 3 part 1: {result}, {timer.ElapsedMilliseconds} ms");
timer.Reset();
timer.Start();
result = 0;

for (var i = 0; i < input.Length - 1; i++)
{
    for (var j = 0; j < input[i].Length - 1; j++)
    {
        if (input[i][j] == '.')
            continue;

        for (var y = i; y < input.Length; y++)
        {
            for (var x = j + 1; x < input[y].Length; x++)
            {
                if (input[y][x] == '.')
                    continue;

                var yDiff = y - i;
                var xDiff = x - j;

                if (j - yDiff < 0 || y + xDiff >= input[i].Length)

                    continue;

                if (input[i + xDiff][j - yDiff] == '#' && input[y + xDiff][x - yDiff] == '#')
                    result++;
            }
        }
    }
}

timer.Stop();
Console.WriteLine($"Day 3 part 2: {result}, {timer.ElapsedMilliseconds} ms");