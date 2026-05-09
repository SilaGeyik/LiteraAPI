using LiteraAPI.Models;
using LiteraAPI.Repositories.Interfaces;
using LiteraAPI.Services.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LiteraAPI.Services.Implementations
{
    public class AuthorService : IAuthorService
    {
        private readonly IAuthorRepository _authorRepository;

        public AuthorService(IAuthorRepository authorRepository)
        {
            _authorRepository = authorRepository;
        }

        public async Task<List<Author>> GetAllAuthors()
        {
            return await _authorRepository.GetAllAuthors();
        }

        public async Task<Author?> GetAuthorById(int id)
        {
            return await _authorRepository.GetAuthorById(id);
        }

    }
}