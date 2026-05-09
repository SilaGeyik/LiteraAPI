using LiteraAPI.Dtos;
using LiteraAPI.Models;
using LiteraAPI.Repositories.Interfaces;
using LiteraAPI.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LiteraAPI.Services.Implementations
{
    public class CommentService : ICommentService
    {
        private readonly ICommentRepository _commentRepository;

        public CommentService(ICommentRepository commentRepository)
        {
            _commentRepository = commentRepository;
        }

        public async Task<List<CommentDto>> GetCommentsByWork(int workId, string currentUserId = "")
        {
            var comments = await _commentRepository.GetCommentsByWork(workId);

            return comments
                .Where(c => c.ReportCount < 5)
                .Select(c => new CommentDto
                {
                    CommentId = c.CommentId,
                    UserId = c.UserId,
                    WorkId = c.WorkId,
                    UserName = c.User?.Name ?? "Bilinmeyen",
                    UserAvatar = c.User?.Name?.Substring(0, 1).ToUpper() ?? "?",
                    CommentText = c.CommentText,
                    Rating = c.Rating,
                    Date = c.Date,
                    IsOwn = (c.UserId == currentUserId)
                }).ToList();
        }

        public async Task<CommentDto> AddComment(string userId, int workId, string commentText, int rating)
        {
            var comment = new Comment
            {
                UserId = userId,
                WorkId = workId,
                CommentText = commentText,
                Rating = rating,
                Date = DateTime.Now,
                ReportCount = 0 
            };

            var result = await _commentRepository.AddComment(comment);

            return new CommentDto
            {
                CommentId = result.CommentId,
                UserId = result.UserId,
                WorkId = result.WorkId,
                UserName = result.User?.Name ?? "Bilinmeyen",
                UserAvatar = result.User?.Name?.Substring(0, 1).ToUpper() ?? "?",
                CommentText = result.CommentText,
                Rating = result.Rating,
                Date = result.Date,
                IsOwn = true
            };
        }

        public async Task<bool> ReportComment(int commentId)
        {
            var comment = await _commentRepository.GetCommentById(commentId);
            if (comment == null) return false;

            comment.ReportCount += 1;

            var result = await _commentRepository.UpdateComment(comment);
            return result != null;
        }

        public async Task<CommentDto?> UpdateComment(int commentId, string commentText, int rating, string currentUserId)
        {
            var comment = await _commentRepository.GetCommentById(commentId);
            if (comment == null || comment.UserId != currentUserId) return null;

            comment.CommentText = commentText;
            comment.Rating = rating;
            comment.Date = DateTime.Now;

            var result = await _commentRepository.UpdateComment(comment);
            if (result == null) return null;

            return new CommentDto
            {
                CommentId = result.CommentId,
                UserId = result.UserId,
                WorkId = result.WorkId,
                UserName = result.User?.Name ?? "Bilinmeyen",
                UserAvatar = result.User?.Name?.Substring(0, 1).ToUpper() ?? "?",
                CommentText = result.CommentText,
                Rating = result.Rating,
                Date = result.Date,
                IsOwn = true
            };
        }

        public async Task<bool> DeleteComment(int commentId, string currentUserId)
        {
            var comment = await _commentRepository.GetCommentById(commentId);
            if (comment == null || comment.UserId != currentUserId) return false;

            return await _commentRepository.DeleteComment(commentId);
        }
    }
}