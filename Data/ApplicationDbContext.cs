using System.Collections.Generic;
using System.Reflection.Emit;
using ASP_HW7.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ASP_HW7.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }


        public DbSet<Order> Orders { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<OrderProduct> OrderProducts { get; set; }


        public DbSet<Event> Events { get; set; }
        public DbSet<Participant> Participants { get; set; }
        public DbSet<EventParticipant> EventParticipants { get; set; }


        public DbSet<Restaurant> Restaurants { get; set; }
        public DbSet<Dish> Dishes { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<DishCategory> DishCategories { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<OrderProduct>().HasKey(op => new { op.OrderId, op.ProductId });
            modelBuilder.Entity<OrderProduct>()
            .HasOne(op => op.Order).WithMany(o => o.OrderProducts).HasForeignKey(op => op.OrderId);
            modelBuilder.Entity<OrderProduct>()
            .HasOne(op => op.Product).WithMany(p => p.OrderProducts).HasForeignKey(op => op.ProductId);


            modelBuilder.Entity<EventParticipant>().HasKey(ep => new { ep.EventId, ep.ParticipantId });
            modelBuilder.Entity<EventParticipant>()
            .HasOne(ep => ep.Event).WithMany(e => e.EventParticipants).HasForeignKey(ep => ep.EventId);
            modelBuilder.Entity<EventParticipant>()
            .HasOne(ep => ep.Participant).WithMany(p => p.EventParticipants).HasForeignKey(ep => ep.ParticipantId);


            modelBuilder.Entity<DishCategory>().HasKey(dc => new { dc.DishId, dc.CategoryId });
            modelBuilder.Entity<DishCategory>()
            .HasOne(dc => dc.Dish).WithMany(d => d.DishCategories).HasForeignKey(dc => dc.DishId);
            modelBuilder.Entity<DishCategory>()
            .HasOne(dc => dc.Category).WithMany(c => c.DishCategories).HasForeignKey(dc => dc.CategoryId);
        }
    }
}