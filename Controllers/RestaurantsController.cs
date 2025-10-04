using ASP_HW7.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ASP_HW7.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MultiModuleApp.Controllers
{
    public class RestaurantsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private const int PageSize = 5;

        public RestaurantsController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index(string search, string dishSort, int page = 1)
        {
            var query = _db.Restaurants
                .Include(r => r.Dishes)
                    .ThenInclude(d => d.DishCategories)
                        .ThenInclude(dc => dc.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(r => r.Name.Contains(search));
                ViewData["CurrentFilter"] = search;
            }

            ViewData["DishSort"] = dishSort;

            var total = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(total / (double)PageSize);

            var restaurants = await query
                .OrderBy(r => r.Name)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            ViewData["Page"] = page;
            ViewData["TotalPages"] = totalPages;

            return View(restaurants);
        }

        public async Task<IActionResult> Details(int id, string dishSort)
        {
            var restaurant = await _db.Restaurants
                .Include(r => r.Dishes)
                    .ThenInclude(d => d.DishCategories)
                        .ThenInclude(dc => dc.Category)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (restaurant == null) return NotFound();

            ViewData["DishSort"] = dishSort;
            return View(restaurant);
        }
    }
}