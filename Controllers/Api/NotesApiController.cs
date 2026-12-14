using Microsoft.AspNetCore.Mvc;
using NoteManager.Services;

namespace NoteManager.Controllers.Api
{
    [ApiController]
    [Route("api/notes")]
    public class NotesApiController : ControllerBase
    {
        private readonly NoteService _noteService;

        public NotesApiController(NoteService noteService)
        {
            _noteService = noteService;
        }

        [HttpGet]
        public async Task<IActionResult> GetNotes()
        {
            var notes = await _noteService.GetNotesAsync();

            return Ok(notes);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetNote(int id)
        {
            var note = await _noteService.GetNoteAsync(id);

            if (note == null)
            {
                return NotFound();
            }

            return Ok(note);
        }
    }
}