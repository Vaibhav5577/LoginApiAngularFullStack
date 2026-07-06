using LoginAngularApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LoginAngularApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestMailController : ControllerBase
    {
        private readonly IEmailService _emailService;

        public TestMailController(IEmailService emailService)
        {
            _emailService = emailService;
        }

        [HttpGet("email")]
        public async Task<IActionResult> SendEmail()
        {
            try
            {
                await _emailService.SendEmailAsync("vaibhavpatil455577@gmail.com", "Test Email", "<h2>Email from LoginAngular</h2>");

                return Ok(new { Message = "Email sent successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Error = ex.Message,
                    InnerException = ex.InnerException?.Message
                });
            }
        }
    }
}
