using LiteraAPI.Models;
using LiteraAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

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
        public async Task<IActionResult> GetUserFavorites(int userId)
        {
            var favorites = await _favoriteService.GetUserFavorites(userId);
            return Ok(favorites);
        }
        [HttpPost]
        public async Task<IActionResult> AddFavorite(Favorite favorite)
        {
            var result = await _favoriteService.AddFavorite(favorite);
            return Ok(result);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFavorite(int id)
        {
            var result = await _favoriteService.DeleteFavorite(id);
            if (!result)
                return NotFound();
            return Ok("Favorite deleted succesfully");
        }
        
        
         
        }
    }

