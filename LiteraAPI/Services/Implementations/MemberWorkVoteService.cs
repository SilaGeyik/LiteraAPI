using LiteraAPI.Data;
using LiteraAPI.Models;
using LiteraAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LiteraAPI.Services.Implementations
{
    public class MemberWorkVoteService : IMemberWorkVoteService
    {
        private readonly LiteraDbContext _context;

        public MemberWorkVoteService(LiteraDbContext context)
        {
            _context = context;
        }

        public async Task<MemberWorkVote> AddOrUpdateVote(MemberWorkVote vote)
        {
            var existingVote = await _context.MemberWorkVotes
                .FirstOrDefaultAsync(v => v.UserId == vote.UserId && v.WorkId == vote.WorkId);

            if (existingVote != null)
            {
                existingVote.Score = vote.Score;
                existingVote.Date = DateTime.Now;
                _context.MemberWorkVotes.Update(existingVote);
                await _context.SaveChangesAsync();
                return existingVote;
            }

            vote.Date = DateTime.Now;
            _context.MemberWorkVotes.Add(vote);
            await _context.SaveChangesAsync();
            return vote;
        }

        public async Task<List<MemberWorkVote>> GetUserVotes(int userId)
        {
            return await _context.MemberWorkVotes
                .Include(v => v.Work)
                .ThenInclude(w => w.Author)
                .Where(v => v.UserId == userId)
                .ToListAsync();
        }

        public async Task<double> GetAverageScoreByWork(int workId)
        {
            var votes = await _context.MemberWorkVotes
                .Where(v => v.WorkId == workId)
                .ToListAsync();

            if (votes.Count == 0)
                return 0;

            return votes.Average(v => v.Score);
        }
    }
}
