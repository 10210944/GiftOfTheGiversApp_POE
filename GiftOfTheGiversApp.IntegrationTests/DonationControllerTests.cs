using System.Net.Http;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using GiftOfTheGiversApp.Data;
using GiftOfTheGiversApp.Models;
using System.Linq;
using System.Text.Json;
using System.Text;

namespace GiftOfTheGiversApp.IntegrationTests
{
    public class DonationControllerTests : IClassFixture<WebApplicationFactory<GiftOfTheGiversApp.Program>>
    {
        private readonly HttpClient _client;

        public DonationControllerTests(WebApplicationFactory<GiftOfTheGiversApp.Program> factory)
        {
            // Configure in-memory database for testing
            var customizedFactory = factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    var descriptor = services.SingleOrDefault(
                        d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));

                    if (descriptor != null)
                        services.Remove(descriptor);

                    services.AddDbContext<ApplicationDbContext>(options =>
                        options.UseInMemoryDatabase("TestDb"));
                });
            });

            _client = customizedFactory.CreateClient();
        }

        [Fact]
        public async Task GetDonations_ReturnsSuccessStatusCode()
        {
            // Arrange: create a donation to ensure DB is not empty
            var donation = new Donation { DonorName = "Test Donor", ResourceType = "Food" };
            var json = JsonSerializer.Serialize(donation);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            await _client.PostAsync("/Donation", content);

            // Act
            var response = await _client.GetAsync("/Donation");

            // Assert
            response.EnsureSuccessStatusCode();
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
        }

        [Fact]
        public async Task PostDonation_CreatesNewDonation_ReturnsCreated()
        {
            // Arrange
            var newDonation = new { DonorName = "Test Donor", ResourceType = "Food" };
            var json = JsonSerializer.Serialize(newDonation);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Act
            var response = await _client.PostAsync("/Donation", content);

            // Assert
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.Created);

            // Optional: validate returned donation
            var responseContent = await response.Content.ReadAsStringAsync();
            var createdDonation = JsonSerializer.Deserialize<Donation>(responseContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
            createdDonation.Should().NotBeNull();
            createdDonation.DonorName.Should().Be("Test Donor");
        }

        [Fact]
        public async Task PutDonation_UpdatesDonation_ReturnsNoContent()
        {
            // Arrange: create a donation first and get its ID
            var donation = new { DonorName = "Update Donor", ResourceType = "Clothes" };
            var jsonCreate = JsonSerializer.Serialize(donation);
            var contentCreate = new StringContent(jsonCreate, Encoding.UTF8, "application/json");

            var createResponse = await _client.PostAsync("/Donation", contentCreate);
            createResponse.EnsureSuccessStatusCode();

            var responseContent = await createResponse.Content.ReadAsStringAsync();
            var createdDonation = JsonSerializer.Deserialize<Donation>(responseContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
            var donationId = createdDonation.Id;

            // Prepare update
            var updatedDonation = new { Id = donationId, DonorName = "Updated Donor", ResourceType = "Books" };
            var jsonUpdate = JsonSerializer.Serialize(updatedDonation);
            var contentUpdate = new StringContent(jsonUpdate, Encoding.UTF8, "application/json");

            // Act
            var response = await _client.PutAsync($"/Donation/{donationId}", contentUpdate);

            // Assert
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task DeleteDonation_DeletesDonation_ReturnsNoContent()
        {
            // Arrange: create a donation first and get its ID
            var donation = new { DonorName = "Delete Donor", ResourceType = "Water" };
            var jsonCreate = JsonSerializer.Serialize(donation);
            var contentCreate = new StringContent(jsonCreate, Encoding.UTF8, "application/json");

            var createResponse = await _client.PostAsync("/Donation", contentCreate);
            createResponse.EnsureSuccessStatusCode();

            var responseContent = await createResponse.Content.ReadAsStringAsync();
            var createdDonation = JsonSerializer.Deserialize<Donation>(responseContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
            var donationId = createdDonation.Id;

            // Act
            var response = await _client.DeleteAsync($"/Donation/{donationId}");

            // Assert
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.NoContent);
        }
    }
}
