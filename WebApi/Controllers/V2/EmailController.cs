using Asp.Versioning;
using Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class EmailController(IEmailSender emailSender) : ControllerBase
{
    private readonly IEmailSender _emailSender = emailSender;

    [HttpPost("send")]
    public async Task<IActionResult> SendEmail([FromQuery] string to,[FromQuery] string subject,[FromQuery] string body)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(to))
                return BadRequest("Email address is required");

            await _emailSender.SendEmailAsync(to, subject, body);

            return Ok("Email sent successfully");
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                Message = "Email sending failed",
                Error = ex.Message
            });
        }
    }
}