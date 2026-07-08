using System.Diagnostics;

namespace ConsoleApp1;

public class AsyncDemo
{
    private static readonly HttpClient _httpClient = new HttpClient();

    public static async Task RunDemoAsync()
    {
        Console.WriteLine("异步高并发");
             
        var stopwatch = Stopwatch.StartNew();
             
        Console.WriteLine("正在并行发起 3 个 I/O 任务...");
             
        Task<string> task1=FetchDataFromApiAsync("Task 1 (User Service)", 1500);
        Task<string> task2=FetchDataFromApiAsync("Task 2 (User Service)", 1000);
        Task<string> task3=FetchDataFromApiAsync("Task 3 (User Service)", 500);
             
        await Task.WhenAll(task1, task2, task3);

        stopwatch.Stop();
        Console.WriteLine("\n所有异步任务已全部完成！");
            
        // 3. 获取结果
        Console.WriteLine($"Result 1: {await task1}");
        Console.WriteLine($"Result 2: {await task2}");
        Console.WriteLine($"Result 3: {await task3}");
             
        Console.WriteLine($"\n总共花费时间: {stopwatch.ElapsedMilliseconds} ms");
    }

    private static async Task<string> FetchDataFromApiAsync(string ServiceName,int delayMs)
    {
        await Task.Delay(delayMs);
        return $"{ServiceName} 返回的数据 (耗时 {delayMs}ms)";
    }
}