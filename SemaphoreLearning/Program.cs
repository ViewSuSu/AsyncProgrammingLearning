namespace SemaphoreLearning
{
    internal class Program
    {
        static SemaphoreSlim semaphore = new SemaphoreSlim(1);

        static async Task Main(string[] args)
        {
            var start = DateTime.Now;
            List<Task<int>> tasks = Enumerable.Range(1, 10).Select(x => ComputeAsync(x)).ToList();
            var results = await Task.WhenAll(tasks);
            Console.WriteLine(string.Join(",", results));
            var end = DateTime.Now;
            Console.WriteLine($"Elapsed:{(end - start).TotalMilliseconds:F4} ms");
            Console.ReadKey();
        }

        static async Task<int> ComputeAsync(int x)
        {
            await semaphore.WaitAsync();
            await Task.Delay(300);
            semaphore.Release();
            return x * x;
        }
    }
}
