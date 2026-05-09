using LiteraAPI.Dtos;
using LiteraAPI.Models;
using LiteraAPI.Models.DTOs;
using LiteraAPI.Repositories.Interfaces;
using LiteraAPI.Services.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LiteraAPI.Services.Implementations
{
    public class WorkService : IWorkService
    {
        private readonly IWorkRepository _workRepository;

        public WorkService(IWorkRepository workRepository)
        {
            _workRepository = workRepository;
        }

        public async Task<Work?> GetWorkById(int id)
        {
            return await _workRepository.GetWorkById(id);
        }

        public async Task<WorkDetailDto?> GetWorkDetailById(int id)  
        {
            var work = await _workRepository.GetWorkById(id);
            if (work == null) return null;

            return new WorkDetailDto
            {
                WorkId = work.WorkId,
                Title = work.Title,
                AuthorId = work.AuthorId,
                AuthorName = work.Author?.AuthorName,
                Description = work.Description,
                Year = work.Year,
                AverageRating = work.AverageRating,
                RatingCount = work.RatingCount
            };
        }

        public async Task<List<WorkListDto>> GetAllWorks()
        {
            var works = await _workRepository.GetAllWorks();
            return works.Select(w => new WorkListDto
            {
                WorkId = w.WorkId,
                Title = w.Title,
                AuthorId = w.AuthorId,
                AuthorName = w.Author?.AuthorName,
                Description = w.Description,
                Year = w.Year,
                AverageRating = w.AverageRating,
                RatingCount = w.RatingCount
            }).ToList();
        }

        public async Task<List<Work>> GetWorksByAuthor(int authorId)
        {
            return await _workRepository.GetWorksByAuthor(authorId);
        }

        public async Task<Work> AddWork(WorkRequestDto dto)
        {
            var work = new Work
            {
                Title = dto.WorkName,
                Description = dto.Description,
                AuthorId = dto.AuthorId,
                Year = dto.Year
            };

            return await _workRepository.AddWork(work);
        }

        public async Task<Work?> UpdateWork(int id, WorkRequestDto dto)
        {
            var existingWork = await _workRepository.GetWorkById(id);
            if (existingWork == null)
                return null;

            existingWork.Title = dto.WorkName;
            existingWork.Description = dto.Description;
            existingWork.AuthorId = dto.AuthorId;
            existingWork.Year = dto.Year;

            return await _workRepository.UpdateWork(existingWork);
        }

        public async Task<bool> DeleteWork(int id)
        {
            return await _workRepository.DeleteWork(id);
        }
    }
}