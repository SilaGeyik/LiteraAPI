using LiteraAPI.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LiteraAPI.Services.Interfaces
{
    public interface IFavoriteService
    {
        Task<List<Favorite>> GetUserFavorites(int userId);
        Task<Favorite> AddFavorite(Favorite favorite);
        Task<bool> DeleteFavorite(int favoriteId);
    }
}
