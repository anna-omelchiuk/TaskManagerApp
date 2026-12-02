using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagerApp.Data;
using TaskManagerApp.Models;

namespace TaskManagerApp.Controllers
{
    [Authorize]
    public class NotesController : Controller
    {
        private readonly AppDbContext _db;

        public NotesController(AppDbContext db)
        {
            _db = db;
        }

        private int GetUserId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        public async Task<IActionResult> Index(string? search)
        {
            int userId = GetUserId();

            var notes = await _db.Notes
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();

            if (!string.IsNullOrWhiteSpace(search))
            {
                notes = notes
                    .Where(n => n.Title.Contains(search, StringComparison.OrdinalIgnoreCase)
                             || n.Text.Contains(search, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            ViewData["Search"] = search;
            return View(notes);
        }

        [HttpPost]
        public async Task<IActionResult> Create(string title, string? text)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                TempData["Error"] = "Заголовок не може бути порожнім";
                return RedirectToAction("Index");
            }

            _db.Notes.Add(new Note
            {
                Title = title.Trim(),
                Text = text?.Trim() ?? "",
                UserId = GetUserId()
            });
            await _db.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            int userId = GetUserId();
            var note = await _db.Notes.FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);

            if (note != null)
            {
                _db.Notes.Remove(note);
                await _db.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
    }
}
