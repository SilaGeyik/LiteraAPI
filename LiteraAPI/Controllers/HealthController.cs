using LiteraAPI.Data;
using Microsoft.AspNetCore.Mvc;
using System;
using LiteraAPI.Data; 

namespace YourProjectNamespace.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HealthController : ControllerBase
    {
        private readonly LiteraDbContext _context; 

        public HealthController(LiteraDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Check()
        {
            try
            {
                
                bool canConnect = _context.Database.CanConnect();

                if (canConnect)
                    return Ok("Litera API ve Veritabanı Uyanık!");

                return StatusCode(500, "API ayakta ama Veritabanı uyuyor.");
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, $"Hata: {ex.Message}");
            }
        }
    }
}