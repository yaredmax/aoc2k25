// See https://aka.ms/new-console-template for more information

using System.Diagnostics;
using System.Text;
using AdventOfCode;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("\n\n");
Console.WriteLine("----- Advent of Code 2025 -----");
Console.WriteLine("\n\n");

int selectedDay;
do
{
    Console.WriteLine("Enter the day (1-12):");
    selectedDay = int.Parse(Console.ReadLine() ?? string.Empty);
} while (selectedDay is < 1 or > 12);

IDay day;
string input;
switch (selectedDay)
{
    case 1:
        day = new Day1();
        input = File.ReadAllText("Inputs/day1.txt");
        break;
    case 2:
        day = new Day2();
        input = File.ReadAllText("Inputs/day2.txt");
        break;
    case 3:
        day = new Day3();
        input = File.ReadAllText("Inputs/day3.txt");
        break;
    case 4:
        day = new Day4();
        input = File.ReadAllText("Inputs/day4.txt");
        break;
    case 5:
        day = new Day5();
        input = File.ReadAllText("Inputs/day5.txt");
        break;
    case 6:
        day = new Day6();
        input = File.ReadAllText("Inputs/day6.txt");
        break;
    case 7:
        day = new Day7();
        input = File.ReadAllText("Inputs/day7.txt");
        break;
    case 8:
        day = new Day8();
        input = File.ReadAllText("Inputs/day8.txt");
        break;
    case 9:
        day = new Day9();
        input = File.ReadAllText("Inputs/day9.txt");
        break;
    case 10:
        day = new Day10();
        input = File.ReadAllText("Inputs/day10.txt");
        break;
    case 11:
        day = new Day11();
        input = File.ReadAllText("Inputs/day11.txt");
        break;
    case 12:
        day = new Day12();
        input = File.ReadAllText("Inputs/day12.txt");
        break;
    default:
        throw new Exception($"Day {selectedDay} not implemented");
}

try
{
    var stopwatch = Stopwatch.StartNew();
    var solution = day.Solution(input);
    stopwatch.Stop();
    Console.WriteLine(
        $"Day {selectedDay} solution is \e[1m{solution}\e[0m. Completed in {stopwatch.ElapsedMilliseconds}ms");
}
catch (DayInProgressException e)
{
    Console.WriteLine(e.Message);
}

Console.WriteLine("\n\nPress any key to close...");
Console.ReadKey(true);