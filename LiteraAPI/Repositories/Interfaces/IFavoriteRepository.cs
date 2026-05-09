using LiteraAPI.Models;
using LiteraAPI.Models.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LiteraAPI.Repositories.Interfaces
{
    public interface IFavoriteRepository
    {
        Task<List<FavoriteDto>> GetFavoritesByUser(string userId);
        Task<Favorite?> GetFavorite(string userId, int workId);
        Task<Favorite> AddFavorite(Favorite favorite);
        Task<bool> RemoveFavorite(int favoriteId);
    }
}