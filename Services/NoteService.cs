using Microsoft.EntityFrameworkCore;
using NoteManager.Data;
using NoteManager.Models;

namespace NoteManager.Services
{
    public class NoteService
    {
        private readonly ApplicationDbContext _context;
        private readonly ImageService _imageService;

        public NoteService(ApplicationDbContext context, ImageService imageService)
        {
            _context = context;
            _imageService = imageService;
        }

        public async Task<List<Note>> GetNotesAsync()
        {
            return await _context.Notes
                .AsNoTracking()
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }

        public async Task<Note?> GetNoteAsync(int id)
        {
            return await _context.Notes
                .AsNoTracking()
                .FirstOrDefaultAsync(n => n.Id == id);
        }

        public async Task<Note> CreateNoteAsync(Note note)
        {
            note.CreatedAt = DateTime.UtcNow;
            note.UpdatedAt = null;

            _context.Notes.Add(note);

            await _context.SaveChangesAsync();

            return note;
        }

        public async Task<bool> UpdateNoteAsync(Note note, bool removeImage=false)
        {
            var existingNote = await _context.Notes.FindAsync(note.Id);

            if (existingNote == null)
            {
                return false;
            }

            string? oldImage = existingNote.ImageFileName;

            existingNote.Title = note.Title;
            existingNote.Content = note.Content;
            existingNote.UpdatedAt = DateTime.UtcNow;

            if (!string.IsNullOrEmpty(note.ImageFileName))
            {
                existingNote.ImageFileName = note.ImageFileName;
            }
            else if (removeImage)
            {
                existingNote.ImageFileName = null;
            }

            await _context.SaveChangesAsync();

            if (oldImage != existingNote.ImageFileName)
            {
                _imageService.DeleteImage(oldImage);
            }

            return true;
        }

        public async Task<bool> DeleteNoteAsync(int id)
        {
            var note = await _context.Notes.FindAsync(id);

            if (note == null)
            {
                return false;
            }

            string? imageFileName = note.ImageFileName;

            _context.Notes.Remove(note);

            await _context.SaveChangesAsync();

            _imageService.DeleteImage(imageFileName);

            return true;
        }
    }
}