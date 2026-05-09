using LiteraAPI.Models;

namespace LiteraAPI.Repositories.Interfaces
{
    public interface IWorkRepository
    {
        Task<List<Work>> GetAllWorks();
        Task<Work?> GetWorkById(int id);
        Task<List<Work>> GetWorksByAuthor(int authorId);
        Task<Work> AddWork(Work work);
        Task<Work> UpdateWork(Work work);
        Task<bool> DeleteWork(int id);
    }
}