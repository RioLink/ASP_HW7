using ASP_HW7.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace ASP_HW7.Models
{
    public class Restaurant
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public ICollection<Dish> Dishes { get; set; } = new List<Dish>();
    }
}