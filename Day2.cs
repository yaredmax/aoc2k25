namespace AdventOfCode;

public class Day2 : IDay
{
    public string Solution(string input)
    {
        var ranges = input.Split(",")
            .Select(range => range.Split("-"))
            .Select(ids => new Range(long.Parse(ids[0]), long.Parse(ids[1]))).ToList();

        long sum = 0;

        foreach (var range in ranges)
        {
            for (var i = range.Min; i <= range.Max; i++)
            {
                if (!IsValid(i))
                {
                    sum += i;
                }
            }
        }

        return sum.ToString();
    }

    private static bool IsValid(long id)
    {
        var s = id.ToString();
        var mid = s.Length / 2;
        return s.Length % 2 != 0 || s[..mid] != s[mid..];
    }

    private struct Range(long min, long max)
    {
        public readonly long Min = min;
        public readonly long Max = max;
    }
}