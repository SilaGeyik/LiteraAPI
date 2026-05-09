using Microsoft.AspNetCore.Mvc;
using LiteraAPI.Dtos;
using LiteraAPI.Services.Interfaces;
using System.Threading.Tasks;

namespace LiteraAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkVotesController : ControllerBase
    {
        private readonly IMemberWorkVoteService _voteService;

        public WorkVotesController(IMemberWorkVoteService voteService)
        {
            _voteService = voteService;
        }

        [HttpPost]
        public async Task<IActionResult> AddOrUpdateVote([FromBody] WorkVoteDto dto)
        {
            try
            {
                if (dto == null)
                    return BadRequest(new { error = "Geçersiz veri" });

                System.Console.WriteLine($"📥 Gelen oy: UserId={dto.UserId}, WorkId={dto.WorkId}, Score={dto.Score}");

                var result = await _voteService.AddOrUpdateVote(dto);
                return Ok(result);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine($"❌ Hata: {ex.Message}");
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("work/{workId}/average")]
        public async Task<IActionResult> GetAverageVote(int workId)
        {
            var average = await _voteService.GetAverageVote(workId);
            return Ok(new { average });
        }

        [HttpGet("user/{userId}/work/{workId}")]
        public async Task<IActionResult> GetUserVote(string userId, int workId)
        {
            var vote = await _voteService.GetUserVote(userId, workId);
            return Ok(vote);
        }
    }
}