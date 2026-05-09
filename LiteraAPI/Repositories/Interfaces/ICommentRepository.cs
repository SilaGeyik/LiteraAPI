using LiteraAPI.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LiteraAPI.Repositories.Interfaces
{
    public interface ICommentRepository
    {
        Task<List<Comment>> GetCommentsByWork(int workId);
        Task<Comment> AddComment(Comment comment);
        Task<Comment?> UpdateComment(Comment comment);
        Task<bool> DeleteComment(int commentId);
        Task<Comment?> GetCommentById(int commentId);
    }
}