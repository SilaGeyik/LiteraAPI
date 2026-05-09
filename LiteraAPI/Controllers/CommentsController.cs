using LiteraAPI.Dtos;
using LiteraAPI.Models.DTOs;
using LiteraAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LiteraAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommentsController : ControllerBase
    {
        private readonly ICommentService _commentService;

        // Yasaklı kelime listesi 
        private readonly List<string> _bannedWords = new List<string>
        {
            "argo1", "kufur1", "kotuKelime1", "saygisizlik"
        };

        public CommentsController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        [HttpGet("work/{workId}")]
        public async Task<IActionResult> GetCommentsByWork(int workId, [FromQuery] string currentUserId = "")
        {
            var comments = await _commentService.GetCommentsByWork(workId, currentUserId);
            return Ok(comments);
        }

        [HttpPost]
        public async Task<IActionResult> AddComment([FromBody] AddCommentDto dto)
        {
            string cleanComment = dto.CommentText;
            foreach (var word in _bannedWords)
            {
                if (cleanComment.Contains(word, StringComparison.OrdinalIgnoreCase))
                {
                    cleanComment = cleanComment.Replace(word, "***", StringComparison.OrdinalIgnoreCase);
                }
            }

          
            var comment = await _commentService.AddComment(dto.UserId, dto.WorkId, cleanComment, dto.Rating);
            return Ok(comment);
        }

        [HttpPost("{commentId}/report")]
        public async Task<IActionResult> ReportComment(int commentId)
        {
            var result = await _commentService.ReportComment(commentId);

            if (!result) return NotFound(new { message = "Yorum bulunamadı." });

            return Ok(new { message = "Şikayetiniz alındı, teşekkürler." });
        }

        [HttpPut("{commentId}")]
        public async Task<IActionResult> UpdateComment(int commentId, [FromBody] UpdateCommentDto dto)
        {
            string cleanUpdate = dto.CommentText;
            foreach (var word in _bannedWords)
            {
                cleanUpdate = cleanUpdate.Replace(word, "***", StringComparison.OrdinalIgnoreCase);
            }

            var comment = await _commentService.UpdateComment(commentId, cleanUpdate, dto.Rating, dto.CurrentUserId);
            if (comment == null) return NotFound();
            return Ok(comment);
        }

        [HttpDelete("{commentId}")]
        public async Task<IActionResult> DeleteComment(int commentId, [FromQuery] string currentUserId)
        {
            var result = await _commentService.DeleteComment(commentId, currentUserId);
            if (!result) return NotFound();
            return Ok(new { message = "Yorum silindi" });
        }
    }
}