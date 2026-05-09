using Microsoft.AspNetCore.Mvc;
using LiteraAPI.Services.Interfaces;
using LiteraAPI.Models.DTOs;
using System.Threading.Tasks;

namespace LiteraAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StatisticsController : ControllerBase
    {
        private readonly IStatisticsService _statisticsService;

        public StatisticsController(IStatisticsService statisticsService)
        {
            _statisticsService = statisticsService;
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserStatistics(string userId)
        {
            try
            {
                var stats = await _statisticsService.GetUserStatistics(userId);
                return Ok(stats);
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}