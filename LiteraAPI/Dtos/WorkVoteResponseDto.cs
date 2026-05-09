using System;

namespace LiteraAPI.Dtos
{
    public class WorkVoteResponseDto
    {
        public int VoteId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public int WorkId { get; set; }
        public int VoteValue { get; set; }
        public DateTime VotedDate { get; set; }
        public double AverageRating { get; set; }
    }
}