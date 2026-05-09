using LiteraAPI.Dtos;
using LiteraAPI.Models;
using LiteraAPI.Models.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LiteraAPI.Services.Interfaces
{
    public interface IWorkService
    {
        Task<Work?> GetWorkById(int id);
        Task<WorkDetailDto?> GetWorkDetailById(int id); 
        Task<List<WorkListDto>> GetAllWorks();
        Task<List<Work>> GetWorksByAuthor(int authorId);
        Task<Work> AddWork(WorkRequestDto dto);
        Task<Work?> UpdateWork(int id, WorkRequestDto dto);
        Task<bool> DeleteWork(int id);
    }
}