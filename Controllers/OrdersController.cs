using System;
using ASP_HW7.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ASP_HW7.Models;
using System.Linq;
using System.Threading.Tasks;

namespace ASP_HW7.Controllers
{
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _db;
        private const int PageSize = 5;

        public OrdersController(ApplicationDbContext db) => _db = db;


        public async Task<IActionResult> Index(string searchCustomer, string sortOrder, int page = 1)
        {
            var query = _db.Orders
                .Include(o => o.OrderProducts)
                    .ThenInclude(op => op.Product)
                .AsQueryable();


            if (!string.IsNullOrWhiteSpace(searchCustomer))
            {
                query = query.Where(o => o.CustomerName.Contains(searchCustomer));
                ViewData["CurrentFilter"] = searchCustomer;
            }


            ViewData["CurrentSort"] = sortOrder;
            if (string.Equals(sortOrder, "date_desc", StringComparison.OrdinalIgnoreCase))
                query = query.OrderByDescending(o => o.OrderDate);
            else
                query = query.OrderBy(o => o.OrderDate);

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
            var order = await _db.Orders
                .Include(o => o.OrderProducts)
                    .ThenInclude(op => op.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return NotFound();

            return View(order);
        }
    }
}