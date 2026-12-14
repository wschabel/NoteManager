using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
using NoteManager.Data;
using NoteManager.Options;

namespace NoteManager.Controllers.Api
{
    [ApiController]
    [Route("health")]
    public class HealthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly SiteOptions _siteOptions;

        public HealthController(
            ApplicationDbContext context,
            IOptionsSnapshot<SiteOptions> siteOptions)
        {
            _context = context;
            _siteOptions = siteOptions.Value;
        }

        [HttpGet]
        public async Task<IActionResult> GetHealth()
        {
            bool databaseConnected =
                await _context.Database.CanConnectAsync();

            var health = new
            {
                application = _siteOptions.SiteName,
                version = _siteOptions.Version,
                status = databaseConnected ? "Healthy" : "Unhealthy",
                database = databaseConnected ? "Connected" : "Disconnected",
                timestamp = DateTime.UtcNow
            };

            if (!databaseConnected)
            {
                return StatusCode(503, health);
            }

            return Ok(health);
        }
    }
}