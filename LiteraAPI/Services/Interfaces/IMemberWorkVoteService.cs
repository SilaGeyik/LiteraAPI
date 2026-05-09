using LiteraAPI.Dtos;
using System.Threading.Tasks;

namespace LiteraAPI.Services.Interfaces
{
    public interface IMemberWorkVoteService
    {
        Task<WorkVoteResponseDto> AddOrUpdateVote(WorkVoteDto dto);
        Task<double> GetAverageVote(int workId);
        Task<WorkVoteResponseDto?> GetUserVote(string userId, int workId);
        Task<bool> DeleteVote(int voteId);
    }
}