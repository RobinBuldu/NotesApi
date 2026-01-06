using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NotesApi.Data;
using NotesApi.Models;
using System.Security.Claims;

namespace NotesApi.Controllers
{
    [Authorize] 
    [ApiController]
    [Route("notes")] 
    public class NotesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public NotesController(AppDbContext context)
        {
            _context = context;
        }

        private int GetCurrentUserId()
        {
            var idClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (idClaim != null && int.TryParse(idClaim.Value, out int userId))
            {
                return userId;
            }
            return 0; 
        }

        [HttpGet]
        public IActionResult GetNotes()
        {
            var userId = GetCurrentUserId();
            var notes = _context.Notes.Where(n => n.UserId == userId).ToList();
            return Ok(notes);
        }

        [HttpPost]
        public IActionResult CreateNote([FromBody] Note note)
        {
            var userId = GetCurrentUserId();

            note.Id = 0; 
            note.UserId = userId;

            _context.Notes.Add(note);
            _context.SaveChanges();

            return Created("", note);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateNote(int id, [FromBody] Note updatedNote)
        {
            var userId = GetCurrentUserId();
            var note = _context.Notes.FirstOrDefault(n => n.Id == id);

            if (note == null)
                return NotFound();

            if (note.UserId != userId)
                return StatusCode(403);

            note.Content = updatedNote.Content;
            _context.SaveChanges();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteNote(int id)
        {
            var userId = GetCurrentUserId();
            var note = _context.Notes.FirstOrDefault(n => n.Id == id);

            if (note == null)
                return NotFound();

            if (note.UserId != userId)
                return StatusCode(403);

            _context.Notes.Remove(note);
            _context.SaveChanges();

            return NoContent();
        }
    }
}