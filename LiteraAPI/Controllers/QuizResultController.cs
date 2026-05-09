using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LiteraAPI.Data;
using LiteraAPI.Models;
using System.Linq;
using System.Threading.Tasks;

namespace LiteraAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuizResultController : ControllerBase
    {
        private readonly LiteraDbContext _context;

        public QuizResultController(LiteraDbContext context) { _context = context; }

        [HttpPost("save")]
        public async Task<IActionResult> SaveQuizResult([FromBody] QuizResult result)
        {
            if (result == null) return BadRequest();

            _context.QuizResults.Add(result);
            await _context.SaveChangesAsync();

            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == result.UserId);
            if (user != null)
            {
               
                user.Points += result.Score;

                _context.Entry(user).State = EntityState.Modified;
                await _context.SaveChangesAsync();
            }

            return Ok(new { message = "Başarılı", currentPoints = user?.Points });
        }
    }
}