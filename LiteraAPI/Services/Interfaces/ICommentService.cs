using LiteraAPI.Dtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LiteraAPI.Services.Interfaces
{
    public interface ICommentService
    {
        Task<List<CommentDto>> GetCommentsByWork(int workId, string currentUserId = "");
        Task<CommentDto> AddComment(string userId, int workId, string commentText, int rating);   
        Task<CommentDto?> UpdateComment(int commentId, string commentText, int rating, string currentUserId);
        Task<bool> DeleteComment(int commentId, string currentUserId);
        Task<bool> ReportComment(int commentId);
    }
}