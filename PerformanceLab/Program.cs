using System.Diagnostics;
using System.Text;
using LanguageLearnApi.Data;
using LanguageLearnApi.Models;
int[] sizes = { 100, 1_000, 10_000, 50_000 };
Console.WriteLine("size;by_id_ms;dictionary_ms;get_all_ms");
foreach (int size in sizes)
{
    var repo = new InMemoryGroupRepository();

    int lastId = 0;
    for (int i = 0; i < size; i++)
    {
        var created = await repo.AddAsync(new Group
        {
            Language = $"English {i % 10}",
            Teacher = $"Teacher {i % 5}",
            Rating = 4.5m
        });
        lastId = created.Id;
    }
    var map = (await repo.GetAllAsync()).ToDictionary(g => g.Id);
    double byId = await MeasureAsync(async () =>
    {
        for (int i = 0; i < 100; i++)
            await repo.GetByIdAsync(lastId);
    }) / 100.0;
    double dict = Measure(() =>
    {
        for (int i = 0; i < 100; i++)
        {
            _ = map[lastId];
        }
    }) / 100.0;
    double all = await MeasureAsync(async () =>
    {
        for (int i = 0; i < 10; i++)
            await repo.GetAllAsync();
    }) / 10.0;
    Console.WriteLine($"{size};{byId:F4};{dict:F6};{all:F3}");
}
Console.WriteLine();
Console.WriteLine("strings_size;plus_ms;builder_ms");
foreach (int size in new[] { 1_000, 10_000, 50_000 })
{
    double plus = Measure(() =>
    {
        var text = "";
        for (int i = 0; i < size; i++)
            text += "x";
    });
    double builder = Measure(() =>
    {
        var sb = new StringBuilder();
        for (int i = 0; i < size; i++)
            sb.Append("x");
        _ = sb.ToString();
    });
    Console.WriteLine($"{size};{plus:F3};{builder:F3}");
}
static double Measure(Action action, int repetitions = 5)
{
    action();
    var times = new List<double>();
    for (int i = 0; i < repetitions; i++)
    {
        var sw = Stopwatch.StartNew();
        action();
        sw.Stop();
        times.Add(sw.Elapsed.TotalMilliseconds);
    }
    times.Sort();
    return times[times.Count / 2];
}
static async Task<double> MeasureAsync(Func<Task> action, int repetitions = 5)
{
    await action();
    var times = new List<double>();
    for (int i = 0; i < repetitions; i++)
    {
        var sw = Stopwatch.StartNew();
        await action();
        sw.Stop();
        times.Add(sw.Elapsed.TotalMilliseconds);
    }
    times.Sort();
    return times[times.Count / 2];
}