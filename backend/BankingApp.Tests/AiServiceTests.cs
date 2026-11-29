using System.Net;
using System.Text;
using System.Text.Json;
using BankingApp.Api.Data;
using BankingApp.Api.Helpers;
using BankingApp.Api.Models;
using BankingApp.Api.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

namespace BankingApp.Tests;

public class AiServiceTests
{
    // Pretends to be Azure OpenAI: records what was sent and returns a prepared answer.
    private class FakeAzure : HttpMessageHandler
    {
        public string Answer { get; set; } = "A short answer.";
        public HttpStatusCode Status { get; set; } = HttpStatusCode.OK;
        public string? Url { get; private set; }
        public string? ApiKey { get; private set; }
        public string? SentBody { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
        {
            Url = request.RequestUri!.ToString();
            ApiKey = request.Headers.GetValues("api-key").Single();
            SentBody = await request.Content!.ReadAsStringAsync(token);

            var body = JsonSerializer.Serialize(new { choices = new[] { new { message = new { content = Answer } } } });
            return new HttpResponseMessage(Status) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
        }
    }

    private static IConfiguration Configured() =>
        new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["AzureOpenAI:Endpoint"] = "https://unit-test.openai.azure.com/openai/something?x=1",
            ["AzureOpenAI:ApiKey"] = "fake-key",
            ["AzureOpenAI:Deployment"] = "test-model"
        }).Build();

    private static AiService Create(AppDbContext db, FakeAzure azure, IConfiguration config) =>
        new(new HttpClient(azure), db, config, NullLogger<AiService>.Instance);

    private static async Task<(AppDbContext Db, int TicketId)> SetUp()
    {
        var db = TestData.CreateDb();
        var customer = new User
        {
            Email = "secret.email@example.com", PasswordHash = "x", Role = UserRole.Customer,
            Profile = new CustomerProfile { FullName = "Rahul Verma", Phone = "+91 98450 12345", Address = "HSR Layout" }
        };
        db.Users.Add(customer);
        await db.SaveChangesAsync();
        var ticket = await new TicketService(db).CreateAsync(customer.Id,
            new() { Subject = "Loan delayed", Message = "This is very frustrating." });
        return (db, ticket.Id);
    }

    [Fact]
    public async Task Summarize_CallsAzureWithTicket_ButNoContactDetails()
    {
        var (db, ticketId) = await SetUp();
        var azure = new FakeAzure { Answer = "Customer asks about a delayed loan." };

        var result = await Create(db, azure, Configured()).SummarizeAsync(ticketId);

        Assert.Equal("Customer asks about a delayed loan.", result.Summary);
        Assert.Equal("https://unit-test.openai.azure.com/openai/v1/chat/completions", azure.Url);
        Assert.Equal("fake-key", azure.ApiKey);
        Assert.Contains("This is very frustrating.", azure.SentBody);
        Assert.Contains("test-model", azure.SentBody);
        Assert.DoesNotContain("secret.email", azure.SentBody);
        Assert.DoesNotContain("98450", azure.SentBody);
        Assert.DoesNotContain("HSR Layout", azure.SentBody);
        Assert.DoesNotContain("Verma", azure.SentBody);
    }

    [Fact]
    public async Task Sentiment_ReadsJson_AndNormalizesTheValue()
    {
        var (db, ticketId) = await SetUp();
        var azure = new FakeAzure { Answer = "{\"sentiment\":\"negative\",\"reason\":\"Frustrated about a delay.\"}" };

        var result = await Create(db, azure, Configured()).AnalyzeSentimentAsync(ticketId);

        Assert.Equal("Negative", result.Sentiment);
        Assert.Equal("Frustrated about a delay.", result.Reason);
    }

    [Fact]
    public async Task NextActions_ReadsTheList()
    {
        var (db, ticketId) = await SetUp();
        var azure = new FakeAzure { Answer = "{\"actions\":[\"Check KYC status\",\"Reply to the customer\"]}" };

        var result = await Create(db, azure, Configured()).SuggestNextActionsAsync(ticketId);

        Assert.Equal(2, result.Actions.Count);
    }

    [Fact]
    public async Task UnreadableAnswer_GivesAClearError()
    {
        var (db, ticketId) = await SetUp();
        var azure = new FakeAzure { Answer = "not json" };

        var ex = await Assert.ThrowsAsync<AppException>(() =>
            Create(db, azure, Configured()).AnalyzeSentimentAsync(ticketId));

        Assert.Equal(502, ex.StatusCode);
    }

    [Fact]
    public async Task WrongKey_IsReportedClearly()
    {
        var (db, ticketId) = await SetUp();
        var azure = new FakeAzure { Status = HttpStatusCode.Unauthorized };

        var ex = await Assert.ThrowsAsync<AppException>(() =>
            Create(db, azure, Configured()).SummarizeAsync(ticketId));

        Assert.Contains("API key", ex.Message);
    }

    [Fact]
    public async Task MissingSettings_SaysAiIsNotConfigured()
    {
        var (db, ticketId) = await SetUp();
        var azure = new FakeAzure();

        var ex = await Assert.ThrowsAsync<AppException>(() =>
            Create(db, azure, new ConfigurationBuilder().Build()).SummarizeAsync(ticketId));

        Assert.Equal(503, ex.StatusCode);
        Assert.Null(azure.Url); // nothing was sent
    }
}
