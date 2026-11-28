using Microsoft.EntityFrameworkCore;
using EventRegistrationAPI_AideedHossain.Models;

namespace EventRegistrationAPI_AideedHossain.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Event> Events { get; set; }

        public DbSet<Registration> Registrations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Event>().HasData(
                new Event
                {
                    EventId = 1,
                    Title = "AWS Cloud Computing Workshop",
                    Location = "Trafalgar Campus",
                    EventDate = new DateTime(2027, 2, 15, 10, 0, 0),
                    Capacity = 30
                },
                new Event
                {
                    EventId = 2,
                    Title = "Software Development Career Fair",
                    Location = "Hazel McCallion Campus",
                    EventDate = new DateTime(2027, 3, 20, 11, 0, 0),
                    Capacity = 50
                },
                new Event
                {
                    EventId = 3,
                    Title = "Game Development Competition",
                    Location = "Trafalgar Campus",
                    EventDate = new DateTime(2027, 2, 20, 10, 0, 0),
                    Capacity = 2
                },
                new Event
                {
                    EventId = 4,
                    Title = "Cybersecurity Workshop",
                    Location = "Trafalgar Campus",
                    EventDate = new DateTime(2026, 9, 15, 9, 0, 0),
                    Capacity = 25
                }
            );

            modelBuilder.Entity<Registration>().HasData(
                new Registration
                {
                    RegistrationId = 1,
                    EventId = 3,
                    StudentName = "Aideed Hossain",
                    Email = "aideed@example.com",
                    RegisteredOn = new DateTime(2026, 11, 20)
                },
                new Registration
                {
                    RegistrationId = 2,
                    EventId = 3,
                    StudentName = "Ryan Patel",
                    Email = "ryan@example.com",
                    RegisteredOn = new DateTime(2026, 11, 21)
                }
            );
        }
    }
}