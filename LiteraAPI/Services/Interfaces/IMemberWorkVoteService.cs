using LiteraAPI.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LiteraAPI.Services.Interfaces
{
    public interface IMemberWorkVoteService
    {
        Task<MemberWorkVote> AddOrUpdateVote(MemberWorkVote vote);
        Task<List<MemberWorkVote>> GetUserVotes(int userId);
        Task<double> GetAverageScoreByWork(int workId);
    }
}
