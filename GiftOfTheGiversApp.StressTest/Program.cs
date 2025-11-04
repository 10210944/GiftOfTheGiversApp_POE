using System;
using System.Net.Http;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        var client = new HttpClient();
        client.BaseAddress = new Uri("https://localhost:7051/"); // Your running web app

        int concurrentUsers = 50; // number of simultaneous users
        int requestsPerUser = 20;  // number of requests each user sends

        var tasks = new Task[concurrentUsers];

        for (int i = 0; i < concurrentUsers; i++)
        {
            tasks[i] = Task.Run(async () =>
            {
                for (int j = 0; j < requestsPerUser; j++)
                {
                    try
                    {
                        var response = await client.GetAsync("Donation");
                        Console.WriteLine($"GET Status: {response.StatusCode}, Time: {response.Headers.Date}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Request failed: {ex.Message}");
                    }
                }
            });
        }

        await Task.WhenAll(tasks);

        Console.WriteLine("Stress test finished.");
    }
}
