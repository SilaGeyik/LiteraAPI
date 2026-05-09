using Microsoft.AspNetCore.Mvc;
using LiteraAPI.Models;
using LiteraAPI.Services.Interfaces;
using System.Threading.Tasks;

namespace LiteraAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(string id)
        {
            var user = await _userService.GetUserById(id);
            if (user == null) return NotFound(new { message = "Kullanıcı bulunamadı" });
            return Ok(new
            {
                userId = user.UserId,
                points = user.Points,
                fiftyFiftyCount = user.FiftyFiftyJokerCount,
                doubleChanceCount = user.DoubleChanceJokerCount,
                skipCount = user.SkipJokerCount
            });
        }

        [HttpGet("{id}/jokers")]
        public async Task<IActionResult> GetUserJokers(string id)
        {
            var user = await _userService.GetUserById(id);
            if (user == null) return NotFound(new { message = "Kullanıcı bulunamadı" });
            return Ok(new
            {
                fiftyFiftyJokerCount = user.FiftyFiftyJokerCount,
                doubleChanceJokerCount = user.DoubleChanceJokerCount,
                skipCount = user.SkipJokerCount
            });
        }

        [HttpPut("{id}/jokers")]
        public async Task<IActionResult> UpdateJokers(string id, [FromBody] JokerUpdateDto jokerUpdate)
        {
            var user = await _userService.GetUserById(id);
            if (user == null) return NotFound(new { message = "Kullanıcı bulunamadı" });

            user.Points = jokerUpdate.Points;
            user.FiftyFiftyJokerCount = jokerUpdate.FiftyFiftyJokerCount;
            user.DoubleChanceJokerCount = jokerUpdate.DoubleChanceJokerCount;
            user.SkipJokerCount = jokerUpdate.SkipJokerCount;

            await _userService.UpdateUser(user);
            return Ok(new { message = "Jokerler ve puan güncellendi" });
        }
        
        [HttpPost("give-reward-jokers/{id}")]
        public async Task<IActionResult> GiveRewardJokers(string id)
        {
            var result = await _userService.GiveRewardJokers(id);
            if (!result.IsSuccess)
                return BadRequest(new { message = result.Message });

            return Ok(new { message = result.Message });
        }
        public class JokerUpdateDto
        {
            public int Points { get; set; } 
            public int FiftyFiftyJokerCount { get; set; }
            public int DoubleChanceJokerCount { get; set; }
            public int SkipJokerCount { get; set; }
        }
    }
}