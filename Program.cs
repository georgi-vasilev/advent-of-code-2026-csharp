string template = "day{0}_input";
#region Day1 
#region Part1
string day1 = string.Format(template, 1);
int result = File.ReadAllLines(day1)
    .Select(int.Parse)
    .GroupBy(x => x)
    .OrderByDescending(x => x.Count())
    .Take(3)
    .Select(x => x.Key)
    .Aggregate((a, b) => a * b);
Console.WriteLine($"Day 1 - Part 1: {result}");
#endregion

#region Part 2
result = File.ReadAllLines(day1)
    .Select(int.Parse)
    .GroupBy(x => x)
    .OrderBy(x => x.Count())
    .Take(3)
    .Select(x => x.Key)
    .Aggregate((a, b) => a * b);
Console.WriteLine($"Day 1 - Part 2: {result}");
#endregion

#region Part 1 &  Part 2 using Heap
var frequencies = File.ReadAllLines(day1)
    .Select(int.Parse)
    .GroupBy(x => x)
    .Select(g => (Number: g.Key, Count: g.Count()))
    .ToList();

var pq = new PriorityQueue<int, int>();
var leastFrequent = new PriorityQueue<int, int>();
foreach (var (Number, Count) in frequencies)
{
    pq.Enqueue(Number, Count);

    if (pq.Count > 3)
    {
        pq.Dequeue();
    }

    leastFrequent.Enqueue(Number, -Count); // Use negative count for least frequent
    if (leastFrequent.Count > 3)
    {
        leastFrequent.Dequeue();
    }
}

int product = 1;
while (pq.TryDequeue(out int number, out _))
{
    product *= number;
}
Console.WriteLine($"Day 1 - Part 2 (Heap solution): {product}");

product = 1;
while (leastFrequent.TryDequeue(out int number, out _))
{
    product *= number;
}
Console.WriteLine($"Day 1 - Part 2 (Heap solution): {product}");
#endregion
#endregion

#region Day2 Part1
string day2 = string.Format(template, 2);
string pattern = "roygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbv";
string input = File.ReadAllText(day2).Trim(); //obbvb

int distance = 0;
int prevPosition = 0;
int i = 0;
int j = 0;
while (i < input.Length)
{
    while (pattern[j % pattern.Length] != input[i])
    {
        j++;
    }

    distance += j - prevPosition;
    prevPosition = j;
    i++;
    j++;
   
}
Console.WriteLine($"Day 2 - Part 1: {distance}");

#region Day2 Part2
string shortPattern = "rvbgyo";
int back = Enumerable.Range(0, 6).LastOrDefault(k => input.Contains(shortPattern[k]));
Console.WriteLine($"Day 2 - Part 2: {6 * input.Length - back}");
#endregion
#endregion