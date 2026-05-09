using LiteraAPI.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LiteraAPI.Services.Interfaces
{
    public interface IAuthorService
    {
        Task<List<Author>> GetAllAuthors();
        Task<Author?> GetAuthorById(int id);
    }
}