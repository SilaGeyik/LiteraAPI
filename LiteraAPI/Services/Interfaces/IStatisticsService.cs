using LiteraAPI.Models.DTOs;
using System.Threading.Tasks;

namespace LiteraAPI.Services.Interfaces
{
    public interface IStatisticsService
    {
        Task<UserStatisticsDto> GetUserStatistics(string userId);
    }
}