using Fundoo_BusinessLogicLayer.Interfaces;
using Fundoo_ModelLayer.DTOs;
using Fundoo_ModelLayer.Entity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Fundoo.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class NotesController : ControllerBase
    {
        private readonly INoteService _service;

        public NotesController(INoteService service)
        {
            _service = service;
        }

        //  CREATE NOTE
        [HttpPost]
        public IActionResult Create(CreateNoteDto dto)
        {
            Guid userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            var note = new Note
            {
                Title = dto.Title,
                Content = dto.Content,
                Color = dto.Color,
                IsPinned = dto.IsPinned,
                IsArchived = dto.IsArchived,
                UserId = userId
            };

            var createdNote = _service.Create(note);

            return Ok(ToResponseDto(createdNote));
        }

        // GET ALL NOTES
        [HttpGet]
        public IActionResult GetAll()
        {
            Guid userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            var notes = _service.GetAll(userId)
                .Select(ToResponseDto);

            return Ok(notes);
        }

        //  UPDATE NOTE
        [HttpPut]
        public IActionResult Update(UpdateNoteDto dto)
        {
            Guid userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            var note = new Note
            {
                NoteId = dto.NoteId,
                Title = dto.Title,
                Content = dto.Content,
                Color = dto.Color,
                IsPinned = dto.IsPinned,
                IsArchived = dto.IsArchived,
                UserId = userId
            };

            var updated = _service.Update(note);

            if (updated == null)
                return NotFound("Note not found");

            return Ok(ToResponseDto(updated));
        }

        //  DELETE NOTE (Soft delete)
        [HttpDelete("{noteId}")]
        public IActionResult Delete(Guid noteId)
        {
            Guid userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            bool deleted = _service.Delete(noteId, userId);

            if (!deleted)
                return NotFound("Note not found");

            return Ok("Note deleted successfully");
        }

        //  Mapping method
        private static NoteResponseDto ToResponseDto(Note note)
        {
            return new NoteResponseDto
            {
                NoteId = note.NoteId,
                Title = note.Title,
                Content = note.Content,
                Color = note.Color,
                IsPinned = note.IsPinned,
                IsArchived = note.IsArchived,
                CreatedAt = note.CreatedAt,
                UpdatedAt = note.UpdatedAt
            };
        }
        [HttpDelete("permanent/{noteId}")]
        public IActionResult PermanentDelete(Guid noteId)
        {
            Guid userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            bool deleted = _service.PermanentDelete(noteId, userId);

            if (!deleted)
                return NotFound("Note not found");

            return Ok("Note permanently deleted");
        }

    }
}
