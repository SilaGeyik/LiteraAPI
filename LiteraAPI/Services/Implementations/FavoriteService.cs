using LiteraAPI.Models;
using LiteraAPI.Models.DTOs;
using LiteraAPI.Repositories.Interfaces;
using LiteraAPI.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LiteraAPI.Services.Implementations
{
    public class FavoriteService : IFavoriteService
    {
        private readonly IFavoriteRepository _favoriteRepository;

        public FavoriteService(IFavoriteRepository favoriteRepository)
        {
            _favoriteRepository = favoriteRepository;
        }

        public async Task<List<FavoriteDto>> GetFavoritesByUser(string userId)
        {
            return await _favoriteRepository.GetFavoritesByUser(userId);
        }

        public async Task<Favorite?> AddFavorite(string userId, int workId)
        {
            try
            {
                var existing = await _favoriteRepository.GetFavorite(userId, workId);
                if (existing != null) return existing;

                var favorite = new Favorite
                {
                    UserId = userId,
                    WorkId = workId,
                    AddedDate = DateTime.Now
                };

                return await _favoriteRepository.AddFavorite(favorite);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<bool> RemoveFavorite(int favoriteId)
        {
            return await _favoriteRepository.RemoveFavorite(favoriteId);
        }

        public async Task<bool> IsFavorite(string userId, int workId)
        {
            var favorite = await _favoriteRepository.GetFavorite(userId, workId);
            return favorite != null;
        }
    }
}