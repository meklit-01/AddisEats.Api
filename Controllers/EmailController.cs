using AddisEats.Api.Services.NotificationServices;
using Microsoft.AspNetCore.Mvc;
using AddisEats.Api.Service.NotificationServices;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class EmailController : ControllerBase
{
    private readonly OrderConfimationEmailService _emailService;

    public EmailController(OrderConfimationEmailService emailService)
    {
        _emailService = emailService;
    }

    [HttpPost("order-confirmation")]
    public async Task<IActionResult> SendTestEmail(
        CancellationToken cancellationToken)
    {
        var result = await _emailService.SendTestAsync(cancellationToken);

        return Ok(result);
    }
}
