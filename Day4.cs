#!/usr/bin/env dotnet

using System.Diagnostics;

Console.WriteLine("Day 4");

var input = File.ReadAllLines("Inputs/day4.txt");
var timer = new Stopwatch();
timer.Start();
var result = 0;
var wildcard = '?';

foreach (var line in input)
{
    result += CheckBarcode(line.ToCharArray());
}

timer.Stop();
Console.WriteLine($"Day 4 part 1: {result}, {timer.ElapsedMilliseconds} ms");
timer.Reset();
timer.Start();

var inputCode = string.Join("", input);
result = CheckBarcode(inputCode.ToCharArray());

timer.Stop();
Console.WriteLine($"Day 3 part 2: {result}, {timer.ElapsedMilliseconds} ms");
return;

int CheckBarcode(char[] barcode)
{
    for (var length = 0; length < barcode.Length; length++)
    {
        var matchingChars = Enumerable.Range(0, length + 1).Select(_ => wildcard).ToArray();
        var matchingIndex = 0;
        var hasFailier = false;
        for (var index = 0; index < barcode.Length; index++)
        {
            if (barcode[index] != wildcard && barcode[index] != matchingChars[matchingIndex] && matchingChars[matchingIndex] != wildcard)
            {
                hasFailier = true;
                break;
            }

            if (barcode[index] != wildcard && matchingChars[matchingIndex] == wildcard)
            {
                matchingChars[matchingIndex] = barcode[index];
            }

            matchingIndex++;
            matchingIndex %= length + 1;
        }

        if (!hasFailier)
        {
            return length + 1;
        }
    }

    return barcode.Length;
}