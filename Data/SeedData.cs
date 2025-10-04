using ASP_HW7.Data;
using ASP_HW7.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;

namespace ASP_HW7.Data
{
    public static class SeedData
    {
        public static void Initialize(ApplicationDbContext db)
        {
            if (db.Products.Any()) return;


            var p1 = new Product { Title = "Widget A", Price = 10m };
            var p2 = new Product { Title = "Widget B", Price = 20m };
            db.Products.AddRange(p1, p2);


            var o1 = new Order { OrderDate = DateTime.UtcNow.AddDays(-4), CustomerName = "Ivan" };
            var o2 = new Order { OrderDate = DateTime.UtcNow.AddDays(-2), CustomerName = "Olena" };
            var o3 = new Order { OrderDate = DateTime.UtcNow.AddDays(-1), CustomerName = "Taras" };
            db.Orders.AddRange(o1, o2, o3);


            db.OrderProducts.AddRange(
            new OrderProduct { Order = o1, Product = p1, Quantity = 2 },
            new OrderProduct { Order = o1, Product = p2, Quantity = 1 },
            new OrderProduct { Order = o2, Product = p2, Quantity = 3 },
            new OrderProduct { Order = o3, Product = p1, Quantity = 1 }
            );


            var ev1 = new Event { Title = "Tech Meetup", Date = DateTime.UtcNow.AddDays(10), Location = "Kyiv" };
            var ev2 = new Event { Title = "Music Fest", Date = DateTime.UtcNow.AddDays(30), Location = "Lviv" };
            db.Events.AddRange(ev1, ev2);


            var pa1 = new Participant { FullName = "Petro", Email = "petro@example.com" };
            var pa2 = new Participant { FullName = "Maria", Email = "maria@example.com" };
            db.Participants.AddRange(pa1, pa2);


            db.EventParticipants.AddRange(
            new EventParticipant { Event = ev1, Participant = pa1 },
            new EventParticipant { Event = ev1, Participant = pa2 },
            new EventParticipant { Event = ev2, Participant = pa2 }
            );


            var cat1 = new Category { Name = "Soups" };
            var cat2 = new Category { Name = "Drinks" };
            db.Categories.AddRange(cat1, cat2);


            var r1 = new Restaurant { Name = "Bistro", Address = "Shevchenko 1" };
            var r2 = new Restaurant { Name = "Cafe Luna", Address = "Khreshchatyk 10" };
            db.Restaurants.AddRange(r1, r2);


            var d1 = new Dish { Title = "Tomato Soup", Price = 5m, Restaurant = r1 };
            var d2 = new Dish { Title = "Lemonade", Price = 2m, Restaurant = r1 };
            var d3 = new Dish { Title = "Borscht", Price = 6m, Restaurant = r2 };
        }
    }
}