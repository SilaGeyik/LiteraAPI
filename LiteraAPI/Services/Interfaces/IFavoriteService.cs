using LiteraAPI.Models;
using LiteraAPI.Models.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LiteraAPI.Services.Interfaces
{
    public interface IFavoriteService
    {
        Task<List<FavoriteDto>> GetFavoritesByUser(string userId);
        Task<Favorite?> AddFavorite(string userId, int workId);
        Task<bool> RemoveFavorite(int favoriteId);
        Task<bool> IsFavorite(string userId, int workId);
    }
}