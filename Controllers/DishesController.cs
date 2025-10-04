using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ASP_HW7.Data;
using ASP_HW7.Models;
using System.Linq;
using System.Threading.Tasks;

namespace ASP_HW7.Controllers
{
    public class DishesController : Controller
    {
        private readonly ApplicationDbContext _db;

        public DishesController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index(int? categoryId, string sortOrder)
        {
            var query = _db.Dishes
                .Include(d => d.Restaurant)
                .Include(d => d.DishCategories).ThenInclude(dc => dc.Category)
                .AsQueryable();

            if (categoryId.HasValue)
            {
                query = query.Where(d => d.DishCategories.Any(dc => dc.CategoryId == categoryId.Value));
                ViewData["CurrentCategory"] = categoryId.Value;
            }

            ViewData["CurrentSort"] = sortOrder;
            if (string.Equals(sortOrder, "price_desc"))
                query = query.OrderByDescending(d => d.Price);
            else
                query = query.OrderBy(d => d.Price);

            var items = await query.ToListAsync();
            ViewBag.Categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync();

            return View(items);
        }

        public async Task<IActionResult> Details(int id)
        {
            var dish = await _db.Dishes
                .Include(d => d.Restaurant)
                .Include(d => d.DishCategories).ThenInclude(dc => dc.Category)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (dish == null) return NotFound();
            return View(dish);
        }
    }
}