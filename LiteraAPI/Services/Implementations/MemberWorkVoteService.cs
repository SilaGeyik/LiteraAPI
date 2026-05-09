using LiteraAPI.Dtos;
using LiteraAPI.Models;
using LiteraAPI.Repositories.Interfaces;
using LiteraAPI.Services.Interfaces;
using System;
using System.Threading.Tasks;

namespace LiteraAPI.Services.Implementations
{
    public class MemberWorkVoteService : IMemberWorkVoteService
    {
        private readonly IMemberWorkVoteRepository _voteRepository;
        private readonly IWorkRepository _workRepository;

        public MemberWorkVoteService(IMemberWorkVoteRepository voteRepository, IWorkRepository workRepository)
        {
            _voteRepository = voteRepository;
            _workRepository = workRepository;
        }

        public async Task<WorkVoteResponseDto> AddOrUpdateVote(WorkVoteDto dto)
        {
            var existingVote = await _voteRepository.GetVote(dto.UserId, dto.WorkId);
            if (existingVote != null)
            {
                existingVote.VoteValue = dto.Score;
                existingVote.VotedDate = DateTime.Now;
                await _voteRepository.UpdateVote(existingVote);
            }
            else
            {
                var newVote = new MemberWorkVote
                {
                    UserId = dto.UserId,
                    WorkId = dto.WorkId,
                    VoteValue = dto.Score,
                    VotedDate = DateTime.Now
                };
                existingVote = await _voteRepository.AddVote(newVote);
            }

            var average = await _voteRepository.GetAverageScoreByWork(dto.WorkId);
            var work = await _workRepository.GetWorkById(dto.WorkId);
            if (work != null)
            {
                work.AverageRating = average;
                await _workRepository.UpdateWork(work);
            }

            return new WorkVoteResponseDto
            {
                VoteId = existingVote!.VoteId,
                UserId = existingVote.UserId,
                WorkId = existingVote.WorkId,
                VoteValue = existingVote.VoteValue,
                VotedDate = existingVote.VotedDate,
                AverageRating = average
            };
        }

        public async Task<double> GetAverageVote(int workId)
        {
            return await _voteRepository.GetAverageScoreByWork(workId);
        }

        public async Task<WorkVoteResponseDto?> GetUserVote(string userId, int workId)
        {
            var vote = await _voteRepository.GetVote(userId, workId);
            if (vote == null) return null;

            return new WorkVoteResponseDto
            {
                VoteId = vote.VoteId,
                UserId = vote.UserId,
                WorkId = vote.WorkId,
                VoteValue = vote.VoteValue,
                VotedDate = vote.VotedDate,
                AverageRating = await _voteRepository.GetAverageScoreByWork(workId)
            };
        }

        public async Task<bool> DeleteVote(int voteId)
        {
            return await _voteRepository.DeleteVote(voteId);
        }
    }
}