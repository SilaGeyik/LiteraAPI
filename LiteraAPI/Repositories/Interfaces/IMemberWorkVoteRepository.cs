using LiteraAPI.Models;
using System.Threading.Tasks;

namespace LiteraAPI.Repositories.Interfaces
{
    public interface IMemberWorkVoteRepository
    {
        Task<MemberWorkVote?> GetVote(string userId, int workId);
        Task<MemberWorkVote> AddVote(MemberWorkVote vote);
        Task<MemberWorkVote> UpdateVote(MemberWorkVote vote);
        Task<double> GetAverageScoreByWork(int workId);
        Task<bool> DeleteVote(int voteId);
    }
}