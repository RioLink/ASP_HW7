using ASP_HW7.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ASP_HW7.Models;
using System.Threading.Tasks;

namespace ASP_HW7.Controllers
{
    public class ParticipantsController : Controller
    {
        private readonly ApplicationDbContext _db;

        public ParticipantsController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var list = await _db.Participants
                .OrderBy(p => p.FullName)
                .ToListAsync();
            return View(list);
        }

        public async Task<IActionResult> Details(int id)
        {
            var participant = await _db.Participants
                .Include(p => p.EventParticipants)
                    .ThenInclude(ep => ep.Event)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (participant == null) return NotFound();

            return View(participant);
        }
    }
}