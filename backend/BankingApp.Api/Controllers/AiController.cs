using BankingApp.Api.Dtos;
using BankingApp.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankingApp.Api.Controllers;

// The AI assistant. Agents only. Nothing here sends a message to the customer:
// the agent reads the suggestion and decides what to do with it.
[ApiController]
[Route("api/ai/tickets/{id:int}")]
[Authorize(Roles = "Agent")]
public class AiController : ControllerBase
{
    private readonly AiService _aiService;

    public AiController(AiService aiService)
    {
        _aiService = aiService;
    }

    // POST /api/ai/tickets/5/summary
    [HttpPost("summary")]
    public async Task<ActionResult<SummaryResponse>> Summary(int id)
    {
        return Ok(await _aiService.SummarizeAsync(id));
    }

    // POST /api/ai/tickets/5/suggest-reply
    [HttpPost("suggest-reply")]
    public async Task<ActionResult<SuggestedReplyResponse>> SuggestReply(int id)
    {
        return Ok(await _aiService.SuggestReplyAsync(id));
    }

    // POST /api/ai/tickets/5/sentiment
    [HttpPost("sentiment")]
    public async Task<ActionResult<SentimentResponse>> Sentiment(int id)
    {
        return Ok(await _aiService.AnalyzeSentimentAsync(id));
    }

    // POST /api/ai/tickets/5/next-actions
    [HttpPost("next-actions")]
    public async Task<ActionResult<NextActionsResponse>> NextActions(int id)
    {
        return Ok(await _aiService.SuggestNextActionsAsync(id));
    }
}
