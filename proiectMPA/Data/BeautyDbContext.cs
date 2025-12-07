using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using proiectMPA.Models;

namespace proiectMPA.Data
{
    public class BeautyDbContext : DbContext
    {
        public BeautyDbContext (DbContextOptions<BeautyDbContext> options)
            : base(options)
        {
        }

        public DbSet<proiectMPA.Models.User> Users { get; set; } = default!;
        public DbSet<proiectMPA.Models.Service> Services { get; set; } = default!;
        public DbSet<proiectMPA.Models.Stylist> Stylists { get; set; } = default!;
        public DbSet<proiectMPA.Models.NailShape> NailShapes { get; set; } = default!;
        public DbSet<proiectMPA.Models.BeautyHistory> BeautyHistories { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed Users
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Name = "Cristina", Age = 24 },
                new User { Id = 2, Name = "Alina", Age = 26 },
                new User { Id = 3, Name = "Ana", Age = 22 },
                new User { Id = 4, Name = "Elena", Age = 28 }
            );

            // Seed Services
            modelBuilder.Entity<Service>().HasData(
                new Service { Id = 1, Name = "Manichiura Clasică", BasePrice = 50 },
                new Service { Id = 2, Name = "Manichiura Semipermanent", BasePrice = 70 },
                new Service { Id = 3, Name = "Pedichiura", BasePrice = 60 }
            );

            // Seed Stylists
            modelBuilder.Entity<Stylist>().HasData(
                new Stylist { Id = 1, Name = "Maria", ExperienceLevel = "Senior" },
                new Stylist { Id = 2, Name = "Ioana", ExperienceLevel = "Mid" },
                new Stylist { Id = 3, Name = "Andreea", ExperienceLevel = "Junior" }
            );

            // Seed NailShapes
            modelBuilder.Entity<NailShape>().HasData(
                new NailShape { Id = 1, Name = "Almond" },
                new NailShape { Id = 2, Name = "Coffin" },
                new NailShape { Id = 3, Name = "Square" },
                new NailShape { Id = 4, Name = "Round" }
            );
        }
    }
}
