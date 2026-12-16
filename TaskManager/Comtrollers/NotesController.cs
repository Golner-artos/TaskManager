using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManager.Data;
using TaskManager.Models;
using TaskManager.ViewModels;




namespace TaskManager.Comtrollers
{
    [Authorize]
    public class NotesController : Controller
    {
        private readonly AppDbContext _db;

        public NotesController(AppDbContext db)
        {
            _db = db;
        }

        // Id текущего пользователя берём из cookie (claim NameIdentifier)
        private int CurrentUserId =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);


        [HttpGet]
        public async Task<IActionResult> Index(string? search)
        {
            var model = new NotesPageViewModel
            {
                Search = search,
                Notes = await LoadNotesAsync(search)
            };

            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind(Prefix = "NewNote")] NoteCreateViewModel newNote)
        {
            if (!ModelState.IsValid)
            {
                var model = new NotesPageViewModel
                {
                    NewNote = newNote,
                    Notes = await LoadNotesAsync(null)
                };
                return View(nameof(Index), model);
            }

            var note = new Note
            {
                Title = newNote.Title.Trim(),
                Content = newNote.Content?.Trim(),
                UserId = CurrentUserId
            };

            _db.Notes.Add(note);
            await _db.SaveChangesAsync();

            TempData["Message"] = "Заметка добавлена";
            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, string? search)
        {

            var note = await _db.Notes
                .FirstOrDefaultAsync(n => n.Id == id && n.UserId == CurrentUserId);

            if (note == null)
                return NotFound();

            _db.Notes.Remove(note);
            await _db.SaveChangesAsync();

            TempData["Message"] = "Заметка удалена";
            return RedirectToAction(nameof(Index), new { search });
        }

        
        private async Task<List<Note>> LoadNotesAsync(string? search)
        {
            var userId = CurrentUserId;
            var query = _db.Notes.Where(n => n.UserId == userId);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var pattern = $"%{search.Trim()}%";
                query = query.Where(n =>
                    EF.Functions.Like(n.Title, pattern) ||
                    (n.Content != null && EF.Functions.Like(n.Content, pattern)));
            }

            return await query
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }
    }
}
