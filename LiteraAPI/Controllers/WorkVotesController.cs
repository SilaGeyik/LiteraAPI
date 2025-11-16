using LiteraAPI.Models;
using LiteraAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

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
        public async Task<IActionResult> AddOrUpdateVote(MemberWorkVote vote)
        {
            var result = await _voteService.AddOrUpdateVote(vote);
            return Ok(result);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserVotes(int userId)
        {
            var votes = await _voteService.GetUserVotes(userId);
            return Ok(votes);
        }

        [HttpGet("work/{workId}/average")]
        public async Task<IActionResult> GetAverageScoreByWork(int workId)
        {
            var avg = await _voteService.GetAverageScoreByWork(workId);
            return Ok(new { WorkId = workId, AverageScore = avg });
        }
    }
}
