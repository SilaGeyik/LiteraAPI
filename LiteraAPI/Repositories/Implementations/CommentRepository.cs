using LiteraAPI.Data;
using LiteraAPI.Models;
using LiteraAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LiteraAPI.Repositories.Implementations
{
    public class CommentRepository : ICommentRepository
    {
        private readonly LiteraDbContext _context;

        public CommentRepository(LiteraDbContext context)
        {
            _context = context;
        }

        public async Task<List<Comment>> GetCommentsByWork(int workId)
        {
            return await _context.Comments
                .Include(c => c.User)
                .Where(c => c.WorkId == workId)
                .OrderByDescending(c => c.Date)
                .ToListAsync();
        }

        public async Task<Comment> AddComment(Comment comment)
        {
            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();
            return comment;
        }

        public async Task<Comment?> UpdateComment(Comment comment)
        {
            _context.Comments.Update(comment);
            await _context.SaveChangesAsync();
            return comment;
        }

        public async Task<bool> DeleteComment(int commentId)
        {
            var comment = await _context.Comments.FindAsync(commentId);
            if (comment == null) return false;
            _context.Comments.Remove(comment);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<Comment?> GetCommentById(int commentId)
        {
            return await _context.Comments
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.CommentId == commentId);
        }
    }
}