using LiteraAPI.Data;
using LiteraAPI.Models;
using LiteraAPI.Models.DTOs;
using LiteraAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LiteraAPI.Repositories.Implementations
{
    public class FavoriteRepository : IFavoriteRepository
    {
        private readonly LiteraDbContext _context;

        public FavoriteRepository(LiteraDbContext context)
        {
            _context = context;
        }

        public async Task<List<FavoriteDto>> GetFavoritesByUser(string userId)
        {
            return await _context.Favorites
                .Where(f => f.UserId == userId)
                .Include(f => f.Work)
                .ThenInclude(w => w!.Author)
                .Select(f => new FavoriteDto
                {
                    FavoriteId = f.FavoriteId,
                    UserId = f.UserId,
                    WorkId = f.WorkId,
                    WorkTitle = f.Work!.Title,
                    AuthorName = f.Work.Author != null ? f.Work.Author.AuthorName : "Bilinmeyen Yazar",
                    AddedDate = f.AddedDate
                })
                .OrderByDescending(f => f.AddedDate)
                .ToListAsync();
        }

        public async Task<Favorite?> GetFavorite(string userId, int workId)
        {
            return await _context.Favorites
                .FirstOrDefaultAsync(f => f.UserId == userId && f.WorkId == workId);
        }

        public async Task<Favorite> AddFavorite(Favorite favorite)
        {
            favorite.AddedDate = DateTime.Now;
            _context.Favorites.Add(favorite);
            await _context.SaveChangesAsync();
            return favorite;
        }

        public async Task<bool> RemoveFavorite(int favoriteId)
        {
            var favorite = await _context.Favorites.FindAsync(favoriteId);
            if (favorite == null) return false;

            _context.Favorites.Remove(favorite);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}