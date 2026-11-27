using BankingApp.Api.Dtos;
using BankingApp.Api.Helpers;
using BankingApp.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankingApp.Api.Controllers;

[ApiController]
[Route("api/notifications")]
[Authorize(Roles = "Customer")]
public class NotificationsController : ControllerBase
{
    private readonly NotificationService _notificationService;

    public NotificationsController(NotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    // GET /api/notifications — the customer's notifications, newest first.
    [HttpGet]
    public async Task<ActionResult<List<NotificationResponse>>> GetMy()
    {
        return Ok(await _notificationService.GetMyAsync(User.GetUserId()));
    }

    // PUT /api/notifications/read-all — called when the Notifications page opens.
    [HttpPut("read-all")]
    public async Task<IActionResult> MarkAllRead()
    {
        await _notificationService.MarkAllReadAsync(User.GetUserId());
        return NoContent();
    }
}
