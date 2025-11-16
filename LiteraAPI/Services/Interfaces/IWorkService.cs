using LiteraAPI.Models;

namespace LiteraAPI.Services
{
    public interface IWorkService
    {
        Task<List<Work>> GetAllWorks();
        Task<Work?> GetWorkById(int id);
        Task<Work> AddWork(Work work);
        Task<bool> DeleteWork(int id);
        Task<Work?> UpdateWork(int id, Work updatedWork);

    }
}
