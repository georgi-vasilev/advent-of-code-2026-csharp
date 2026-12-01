string template = "day{0}_input";
string day1 = string.Format(template, 1);
int result = File.ReadAllLines(day1)
    .Select(int.Parse)
    .GroupBy(x => x)
    .OrderByDescending(x => x.Count())
    .Take(3)
    .Select(x => x.Key)
    .Aggregate((a, b) => a * b);

var frequencies = File.ReadAllLines(day1)
    .Select(int.Parse)
    .GroupBy(x => x)
    .Select(g => (Number : g.Key, Count: g.Count()))
    .ToList();

var pq = new PriorityQueue<int, int>();
foreach (var (Number, Count) in frequencies)
{
    pq.Enqueue(Number, Count);

    if(pq.Count > 3)
    {
        pq.Dequeue();
    }
}

int product = 1;
while (pq.TryDequeue(out int number, out _))
{
    product *= number;
}

Console.WriteLine(product);