namespace AdventOfCode;

public class Day1 : IDay
{
    public string Solution(string input)
    {
        var turns = input.Split("\n").Select(se => se[..1] == "R" ? int.Parse(se[1..]) : -int.Parse(se[1..]))
            .ToList();

        var dial = 50;
        var password = 0;
        foreach (var turn in turns)
        {
            dial = (dial + turn + 100) % 100;

            if (dial == 0)
            {
                password++;
            }
        }

        return password.ToString();
    }
}