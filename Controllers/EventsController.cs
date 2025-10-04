using ASP_HW7.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ASP_HW7.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ASP_HW7.Controllers
{
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private const int PageSize = 10;

        public EventsController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index(string q, string sortOrder, int page = 1)
        {
            var query = _db.Events
                .Include(e => e.EventParticipants)
                    .ThenInclude(ep => ep.Participant)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                query = query.Where(e => e.Title.Contains(q) || e.Location.Contains(q));
                ViewData["CurrentFilter"] = q;
            }

            ViewData["CurrentSort"] = sortOrder;
            if (string.Equals(sortOrder, "participants_desc", StringComparison.OrdinalIgnoreCase))
                query = query.OrderByDescending(e => e.EventParticipants.Count);
            else if (string.Equals(sortOrder, "participants_asc", StringComparison.OrdinalIgnoreCase))
                query = query.OrderBy(e => e.EventParticipants.Count);
            else
                query = query.OrderBy(e => e.Date);

            var total = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(total / (double)PageSize);

            var items = await query
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            ViewData["Page"] = page;
            ViewData["TotalPages"] = totalPages;

            return View(items);
        }


        public async Task<IActionResult> Details(int id)
        {
            var ev = await _db.Events
                .Include(e => e.EventParticipants)
                    .ThenInclude(ep => ep.Participant)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (ev == null) return NotFound();
            return View(ev);
        }
    }
}