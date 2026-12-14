using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NoteManager.Models;
using NoteManager.Services;
using NoteManager.ViewModels;
using Microsoft.Extensions.Options;
using NoteManager.Options;

namespace NoteManager.Controllers
{
    public class NotesController : Controller
    {
        private readonly NoteService _noteService;
        private readonly ImageService _imageService;
        private readonly SiteOptions _siteOptions;

        public NotesController(NoteService noteService, ImageService imageService, IOptionsSnapshot<SiteOptions> siteOptions)
        {
            _noteService = noteService;
            _imageService = imageService;
            _siteOptions = siteOptions.Value;
        }

        private void ValidateAttachment(IFormFile? image)
        {
            if (image == null)
            {
                return;
            }

            if (!_siteOptions.EnableImageAttachments)
            {
                ModelState.AddModelError(
                    nameof(NoteViewModel.Image),
                    "Image attachments are currently disabled.");

                return;
            }

            string? error = _imageService.ValidateImage(image);

            if (error != null)
            {
                ModelState.AddModelError(
                    nameof(NoteViewModel.Image), error);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var notes = await _noteService.GetNotesAsync();

            return View(notes);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var note = await _noteService.GetNoteAsync(id);

            if (note == null)
            {
                return NotFound();
            }

            return View(note);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View(new NoteViewModel());
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(NoteViewModel model)
        {
            ValidateAttachment(model.Image);

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var note = new Note
            {
                Title = model.Title.Trim(),
                Content = model.Content.Trim()
            };

            if (model.Image != null)
            {
                note.ImageFileName =
                    await _imageService.SaveImageAsync(model.Image);
            }

            await _noteService.CreateNoteAsync(note);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var note = await _noteService.GetNoteAsync(id);

            if (note == null)
            {
                return NotFound();
            }

            var model = new NoteViewModel
            {
                Id = note.Id,
                Title = note.Title,
                Content = note.Content,
                ExistingImageFileName = note.ImageFileName
            };

            return View(model);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, NoteViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            var existingNote = await _noteService.GetNoteAsync(id);

            if (existingNote == null)
            {
                return NotFound();
            }

            model.ExistingImageFileName = existingNote.ImageFileName;

            ValidateAttachment(model.Image);

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var note = new Note
            {
                Id = id,
                Title = model.Title.Trim(),
                Content = model.Content.Trim()
            };

            if (model.Image != null)
            {
                note.ImageFileName =
                    await _imageService.SaveImageAsync(model.Image);
            }

            if (!await _noteService.UpdateNoteAsync(note, model.RemoveImage))
            {
                _imageService.DeleteImage(note.ImageFileName);

                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var note = await _noteService.GetNoteAsync(id);

            if (note == null)
            {
                return NotFound();
            }

            return View(note);
        }

        [HttpPost]
        [ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!await _noteService.DeleteNoteAsync(id))
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}