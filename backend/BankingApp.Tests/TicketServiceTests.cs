using BankingApp.Api.Data;
using BankingApp.Api.Dtos;
using BankingApp.Api.Helpers;
using BankingApp.Api.Models;
using BankingApp.Api.Services;

namespace BankingApp.Tests;

public class TicketServiceTests
{
    private static async Task<(AppDbContext Db, int CustomerId, int OtherCustomerId, int AgentId)> SetUp()
    {
        var db = TestData.CreateDb();
        var customer = new User
        {
            Email = "c@test", PasswordHash = "x", Role = UserRole.Customer,
            Profile = new CustomerProfile { FullName = "Rahul Verma", Phone = "+91 98450 12345", Address = "Bengaluru" }
        };
        var other = new User { Email = "o@test", PasswordHash = "x", Role = UserRole.Customer };
        var agent = new User { Email = "a@test", PasswordHash = "x", Role = UserRole.Agent, FullName = "Neha Kapoor" };
        db.Users.AddRange(customer, other, agent);
        await db.SaveChangesAsync();
        return (db, customer.Id, other.Id, agent.Id);
    }

    private static CreateTicketRequest NewTicket() =>
        new() { Subject = "Loan delayed", Message = "When will my loan be approved?" };

    [Fact]
    public async Task Create_StoresTicketWithFirstMessage()
    {
        var (db, customerId, _, _) = await SetUp();

        var ticket = await new TicketService(db).CreateAsync(customerId, NewTicket());

        Assert.Equal($"TCK-{ticket.Id:D4}", ticket.ReferenceNo);
        var message = Assert.Single(ticket.Messages);
        Assert.Equal("Rahul Verma", message.SenderName);
        Assert.Equal(UserRole.Customer, message.SenderRole);
    }

    [Fact]
    public async Task AgentReply_AppearsWithAgentName()
    {
        var (db, customerId, _, agentId) = await SetUp();
        var service = new TicketService(db);
        var ticket = await service.CreateAsync(customerId, NewTicket());

        var updated = await service.AddMessageAsync(ticket.Id, agentId, isAgent: true,
            new AddMessageRequest { Message = "We are checking." });

        Assert.Equal(2, updated.Messages.Count);
        Assert.Equal("Neha Kapoor", updated.Messages[1].SenderName);
        Assert.Equal(UserRole.Agent, updated.Messages[1].SenderRole);
    }

    [Fact]
    public async Task Customer_CannotOpenOrReplyToSomeoneElsesTicket()
    {
        var (db, customerId, otherId, _) = await SetUp();
        var service = new TicketService(db);
        var ticket = await service.CreateAsync(customerId, NewTicket());

        var open = await Assert.ThrowsAsync<AppException>(() => service.GetByIdAsync(ticket.Id, otherId, isAgent: false));
        var reply = await Assert.ThrowsAsync<AppException>(() =>
            service.AddMessageAsync(ticket.Id, otherId, isAgent: false, new AddMessageRequest { Message = "hi" }));

        Assert.Equal(404, open.StatusCode);
        Assert.Equal(404, reply.StatusCode);
    }

    [Fact]
    public async Task List_CustomerSeesOwn_AgentSeesAll()
    {
        var (db, customerId, otherId, agentId) = await SetUp();
        var service = new TicketService(db);
        await service.CreateAsync(customerId, NewTicket());
        await service.CreateAsync(otherId, NewTicket());

        Assert.Single(await service.GetListAsync(customerId, isAgent: false));
        Assert.Equal(2, (await service.GetListAsync(agentId, isAgent: true)).Count);
    }
}
