using LiteraAPI.Models;
using LiteraAPI.Repositories.Interfaces;
using LiteraAPI.Services.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LiteraAPI.Services.Implementations
{
    public class QuestionService : IQuestionService
    {
        private readonly IQuestionRepository _questionRepository;

        public QuestionService(IQuestionRepository questionRepository)
        {
            _questionRepository = questionRepository;
        }

        public async Task<List<Question>> GetQuizQuestions(string? category, int count, List<int> solvedIds)
        {
            return await _questionRepository.GetQuizQuestions(category, count, solvedIds);
        }

        public async Task<Dictionary<string, int>> GetAllCategoryCounts()
        {
            return await _questionRepository.GetCategoryCounts();
        }

        public async Task<List<Question>> GetAllQuestions() => await _questionRepository.GetAllQuestions();
        public async Task<List<Question>> GetQuestionsByCategory(string cat) => await _questionRepository.GetQuestionsByCategory(cat);
        public async Task<Question?> GetQuestionById(int id) => await _questionRepository.GetQuestionById(id);
    }
}