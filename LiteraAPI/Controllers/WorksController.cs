using LiteraAPI.Dtos;
using LiteraAPI.Models.DTOs;
using LiteraAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace LiteraAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorksController : ControllerBase
    {
        private readonly IWorkService _workService;

        public WorksController(IWorkService workService)
        {
            _workService = workService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllWorks()
        {
            var works = await _workService.GetAllWorks();
            return Ok(works);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetWorkById(int id)
        {
            try
            {
                var work = await _workService.GetWorkDetailById(id);  
                if (work == null)
                    return NotFound(new { error = "Eser bulunamadı" });

                return Ok(work);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine($"❌ Hata: {ex.Message}");
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("author/{authorId}")]
        public async Task<IActionResult> GetWorksByAuthor(int authorId)
        {
            var works = await _workService.GetWorksByAuthor(authorId);
            return Ok(works);
        }

        [HttpPost]
        public async Task<IActionResult> AddWork([FromBody] WorkRequestDto dto)
        {
            var work = await _workService.AddWork(dto);
            return Ok(work);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateWork(int id, [FromBody] WorkRequestDto dto)
        {
            var work = await _workService.UpdateWork(id, dto);
            if (work == null)
                return NotFound();
            return Ok(work);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWork(int id)
        {
            var result = await _workService.DeleteWork(id);
            if (!result)
                return NotFound();
            return Ok(new { message = "Eser silindi" });
        }
    }
}