using BankingApp.Api.Dtos;
using BankingApp.Api.Helpers;
using BankingApp.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankingApp.Api.Controllers;

[ApiController]
[Route("api/tickets")]
[Authorize(Roles = "Customer,Agent")]
public class TicketsController : ControllerBase
{
    private readonly TicketService _ticketService;

    public TicketsController(TicketService ticketService)
    {
        _ticketService = ticketService;
    }

    private bool IsAgent => User.IsInRole("Agent");

    // POST /api/tickets — customer raises a ticket.
    [HttpPost]
    [Authorize(Roles = "Customer")]
    public async Task<ActionResult<TicketDetailResponse>> Create(CreateTicketRequest request)
    {
        return Ok(await _ticketService.CreateAsync(User.GetUserId(), request));
    }

    // GET /api/tickets — customer: own tickets; agent: all tickets.
    [HttpGet]
    public async Task<ActionResult<List<TicketResponse>>> GetList()
    {
        return Ok(await _ticketService.GetListAsync(User.GetUserId(), IsAgent));
    }

    // GET /api/tickets/5 — ticket with its messages.
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TicketDetailResponse>> GetById(int id)
    {
        return Ok(await _ticketService.GetByIdAsync(id, User.GetUserId(), IsAgent));
    }

    // POST /api/tickets/5/messages — add a reply.
    [HttpPost("{id:int}/messages")]
    public async Task<ActionResult<TicketDetailResponse>> AddMessage(int id, AddMessageRequest request)
    {
        return Ok(await _ticketService.AddMessageAsync(id, User.GetUserId(), IsAgent, request));
    }
}
