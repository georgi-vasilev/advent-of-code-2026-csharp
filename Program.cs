string template = "day{0}_input";
string day1 = string.Format(template, 1);
int result = File.ReadAllLines(day1)
    .Select(int.Parse)
    .GroupBy(x => x)
    .OrderByDescending(x => x.Count())
    .Take(3)
    .Select(x => x.Key)
    .Aggregate((a, b) => a * b);

Console.WriteLine(result);