using LiteraAPI.Dtos;
using LiteraAPI.Models;
using LiteraAPI.Services;
using LiteraAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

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
        public async Task<IActionResult> GetAll()
        {
            var works = await _workService.GetAllWorks();
            return Ok(works);
        }

        [HttpPost]
        public async Task<IActionResult> AddWork(WorkRequestDto dto)
        {
            var work = new Work
            {
                WorkName = dto.WorkName,
                Period = dto.Period,
                Description = dto.Description,
                AuthorId = dto.AuthorId
            };

            await _workService.AddWork(work);
            return Ok("Work added successfully.");
        }
    }
}
