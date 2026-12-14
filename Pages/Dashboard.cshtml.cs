using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NoteManager.Models;
using NoteManager.Services;

namespace NoteManager.Pages
{
    public class DashboardModel : PageModel
    {
        private readonly NoteService _noteService;

        public int TotalNotes { get; private set; }

        public int NotesWithImages { get; private set; }

        public int NotesWithoutImages { get; private set; }

        public List<Note> RecentNotes { get; private set; } = new();

        public DashboardModel(NoteService noteService)
        {
            _noteService = noteService;
        }

        public async Task OnGetAsync()
        {
            var notes = await _noteService.GetNotesAsync();

            TotalNotes = notes.Count;

            NotesWithImages = notes.Count(n =>
                !string.IsNullOrEmpty(n.ImageFileName));

            NotesWithoutImages = TotalNotes - NotesWithImages;

            RecentNotes = notes.Take(5).ToList();
        }
    }
}