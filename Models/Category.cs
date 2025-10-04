using ASP_HW7.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace ASP_HW7.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public ICollection<DishCategory> DishCategories { get; set; } = new List<DishCategory>();
    }
}