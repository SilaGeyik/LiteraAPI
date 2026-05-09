using Microsoft.AspNetCore.Mvc;
using LiteraAPI.Services.Interfaces;
using LiteraAPI.Models.DTOs;
using System.Threading.Tasks;

namespace LiteraAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuestionsController : ControllerBase
    {
        private readonly IQuestionService _questionService;

        public QuestionsController(IQuestionService questionService)
        {
            _questionService = questionService;
        }

        [HttpPost("get-quiz")]
        public async Task<IActionResult> GetQuizQuestions([FromBody] QuizRequestDto request)
        {
            var questions = await _questionService.GetQuizQuestions(request.Category, request.Count, request.SolvedIds);
            return Ok(questions);
        }

        [HttpGet("category-counts")]
        public async Task<IActionResult> GetCategoryCounts()
        {
            var counts = await _questionService.GetAllCategoryCounts();
            return Ok(counts);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllQuestions() => Ok(await _questionService.GetAllQuestions());

        [HttpGet("category/{category}")]
        public async Task<IActionResult> GetQuestionsByCategory(string category) => Ok(await _questionService.GetQuestionsByCategory(category));

        [HttpGet("{id}")]
        public async Task<IActionResult> GetQuestionById(int id)
        {
            var question = await _questionService.GetQuestionById(id);
            return question == null ? NotFound() : Ok(question);
        }
    }
}