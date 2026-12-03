using System.Diagnostics;
using var http = new HttpClient
{
    BaseAddress = new Uri("http://localhost:5248/"),
    Timeout = TimeSpan.FromSeconds(30),
};
int[] loads = { 1, 10, 50 };
Console.WriteLine("load;total_ms;avg_ms;ok;errors");
foreach (int load in loads)
{
    var tasks = Enumerable.Range(0, load)
        .Select(_ => http.GetAsync("api/groups?page=1&pageSize=50"))
        .ToArray();
    var sw = Stopwatch.StartNew();
    try
    {
        await Task.WhenAll(tasks);
    }
    catch
    {
    }
    sw.Stop();
    int ok = tasks.Count(t =>
        t.IsCompletedSuccessfully && t.Result.IsSuccessStatusCode);
    double avg = sw.ElapsedMilliseconds / (double)load;
    Console.WriteLine($"{load};{sw.ElapsedMilliseconds};{avg:F0};{ok};{load - ok}");
}