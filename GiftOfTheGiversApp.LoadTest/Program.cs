using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Diagnostics;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        // Ignore HTTPS certificate errors (safe for local testing)
        var handler = new HttpClientHandler();
        handler.ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;

        using var client = new HttpClient(handler);

        // Set your web app base address
        client.BaseAddress = new Uri("https://localhost:7051"); // <-- your running web app

        // Seed initial donations so GET requests have data
        var initialDonations = new[]
        {
            new { DonorName = "Alice", ResourceType = "Food" },
            new { DonorName = "Bob", ResourceType = "Water" },
            new { DonorName = "Charlie", ResourceType = "Clothes" }
        };

        foreach (var donation in initialDonations)
        {
            var json = JsonSerializer.Serialize(donation);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PostAsync("/Donation", content);
            Console.WriteLine($"Seed POST: {response.StatusCode}");
        }

        // Simulate load: multiple GET requests
        for (int i = 0; i < 10; i++)
        {
            var stopwatch = Stopwatch.StartNew();
            var response = await client.GetAsync("/Donation");
            stopwatch.Stop();

            Console.WriteLine($"GET #{i + 1} Status: {response.StatusCode}, Time: {stopwatch.ElapsedMilliseconds} ms");
        }

        // Simulate load: multiple POST requests
        for (int i = 0; i < 5; i++)
        {
            var newDonation = new
            {
                DonorName = $"Donor{i + 1}",
                ResourceType = "Food"
            };
            var json = JsonSerializer.Serialize(newDonation);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var stopwatch = Stopwatch.StartNew();
            var response = await client.PostAsync("/Donation", content);
            stopwatch.Stop();

            Console.WriteLine($"POST #{i + 1} Status: {response.StatusCode}, Time: {stopwatch.ElapsedMilliseconds} ms");
        }

        Console.WriteLine("Load test finished.");
    }
}
