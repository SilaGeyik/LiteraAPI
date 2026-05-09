using Microsoft.AspNetCore.Mvc;
using LiteraAPI.Models.DTOs;
using LiteraAPI.Services.Interfaces;
using System.Threading.Tasks;

namespace LiteraAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FavoritesController : ControllerBase
    {
        private readonly IFavoriteService _favoriteService;

        public FavoritesController(IFavoriteService favoriteService)
        {
            _favoriteService = favoriteService;
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserFavorites(string userId)
        {
            try
            {
                var favorites = await _favoriteService.GetFavoritesByUser(userId);
                return Ok(favorites);
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddFavorite([FromBody] FavoriteCreateDto dto)
        {
            try
            {
                var favorite = await _favoriteService.AddFavorite(dto.UserId, dto.WorkId);
                if (favorite == null)
                    return BadRequest(new { error = "Favori eklenemedi" });

                return Ok(new { favoriteId = favorite.FavoriteId });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpDelete("{favoriteId}")]
        public async Task<IActionResult> RemoveFavorite(int favoriteId)
        {
            try
            {
                var result = await _favoriteService.RemoveFavorite(favoriteId);
                if (!result)
                    return NotFound(new { error = "Favori bulunamadı" });

                return Ok(new { message = "Favori silindi" });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}