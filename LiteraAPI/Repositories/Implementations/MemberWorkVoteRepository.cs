using LiteraAPI.Data;
using LiteraAPI.Models;
using LiteraAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace LiteraAPI.Repositories.Implementations
{
    public class MemberWorkVoteRepository : IMemberWorkVoteRepository
    {
        private readonly LiteraDbContext _context;

        public MemberWorkVoteRepository(LiteraDbContext context)
        {
            _context = context;
        }

        public async Task<MemberWorkVote?> GetVote(string userId, int workId)
        {
            return await _context.MemberWorkVotes
                .FirstOrDefaultAsync(v => v.UserId == userId && v.WorkId == workId);
        }

        public async Task<MemberWorkVote> AddVote(MemberWorkVote vote)
        {
            vote.VotedDate = System.DateTime.Now;
            await _context.MemberWorkVotes.AddAsync(vote);
            await _context.SaveChangesAsync();
            return vote;
        }

        public async Task<MemberWorkVote> UpdateVote(MemberWorkVote vote)
        {
            _context.MemberWorkVotes.Update(vote);
            await _context.SaveChangesAsync();
            return vote;
        }

        public async Task<double> GetAverageScoreByWork(int workId)
        {
            var votes = await _context.MemberWorkVotes
                .Where(v => v.WorkId == workId)
                .Select(v => v.VoteValue)
                .ToListAsync();

            return votes.Any() ? votes.Average() : 0;
        }

        public async Task<bool> DeleteVote(int voteId)
        {
            var vote = await _context.MemberWorkVotes.FindAsync(voteId);
            if (vote == null) return false;

            _context.MemberWorkVotes.Remove(vote);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}