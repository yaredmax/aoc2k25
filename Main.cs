// See https://aka.ms/new-console-template for more information

using AdventOfCode;

Console.WriteLine("\n\n");
Console.WriteLine("----- Advent of Code 2025 -----");
Console.WriteLine("\n\n");

int input;
do
{
    Console.WriteLine("Enter the day (1-12):");
    input = int.Parse(Console.ReadLine() ?? string.Empty);
} while (input is < 1 or > 12);

Day day = input switch
{
    1 => new Day1(),
    2 => new Day2(),
    3 => new Day3(),
    4 => new Day4(),
    5 => new Day5(),
    6 => new Day6(),
    7 => new Day7(),
    8 => new Day8(),
    9 => new Day9(),
    10 => new Day10(),
    11 => new Day11(),
    12 => new Day12(),
    _ => throw new Exception($"Day {input} not implemented")
};

try
{
    day.Solution();
}
catch (DayInProgressException e)
{
    Console.WriteLine(e.Message);
}

Console.WriteLine("\n\nPress any key to close...");
Console.ReadKey(true);