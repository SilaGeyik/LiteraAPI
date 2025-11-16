using LiteraAPI.Data;
using LiteraAPI.Models;
using LiteraAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LiteraAPI.Services.Implementations
{
    public class FavoriteService : IFavoriteService
    {
        private readonly LiteraDbContext _context;

        public FavoriteService(LiteraDbContext context)
        {
            _context = context;
        }

        public async Task<List<Favorite>> GetUserFavorites(int userId)
        {
            return await _context.Favorites
                .Include(f => f.Work)
                .ThenInclude(w => w.Author)
                .Where(f => f.UserId == userId)
                .ToListAsync();
        }

        public async Task<Favorite> AddFavorite(Favorite favorite)
        {
            _context.Favorites.Add(favorite);
            await _context.SaveChangesAsync();
            return favorite;
        }

        public async Task<bool> DeleteFavorite(int favoriteId)
        {
            var favorite = await _context.Favorites.FindAsync(favoriteId);
            if (favorite == null)
                return false;

            _context.Favorites.Remove(favorite);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
