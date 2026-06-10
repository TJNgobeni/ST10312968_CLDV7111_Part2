using EventEase.Models;
using Microsoft.EntityFrameworkCore;

namespace EventEase.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Venue> Venues { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<EventType> EventTypes { get; set; }
        public DbSet<Booking> Bookings { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Event -> EventType relationship
            modelBuilder.Entity<Event>()
                .HasOne(e => e.EventType)
                .WithMany(et => et.Events)
                .HasForeignKey(e => e.EventTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Booking -> Venue relationship
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Venue)
                .WithMany(v => v.Bookings)
                .HasForeignKey(b => b.VenueId)
                .OnDelete(DeleteBehavior.Restrict);

            // Booking -> Event relationship
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Event)
                .WithMany(e => e.Bookings)
                .HasForeignKey(b => b.EventId)
                .OnDelete(DeleteBehavior.Restrict);

            // Unique index on BookingReference
            modelBuilder.Entity<Booking>()
                .HasIndex(b => b.BookingReference)
                .IsUnique();

            // Seed Event Types
            modelBuilder.Entity<EventType>().HasData(
                new EventType { EventTypeId = 1, Name = "Conference", Description = "Business conferences and professional gatherings" },
                new EventType { EventTypeId = 2, Name = "Wedding", Description = "Wedding ceremonies and receptions" },
                new EventType { EventTypeId = 3, Name = "Concert", Description = "Live music performances and shows" },
                new EventType { EventTypeId = 4, Name = "Exhibition", Description = "Art exhibitions, trade shows, and displays" },
                new EventType { EventTypeId = 5, Name = "Corporate", Description = "Corporate events, team building, and meetings" }
            );

            // Seed Venues with availability
            modelBuilder.Entity<Venue>().HasData(
                new Venue { VenueId = 1, VenueName = "Grand Ballroom", Location = "123 Main Street, Johannesburg", Capacity = 500, Description = "A stunning ballroom perfect for gala dinners and large celebrations.", IsAvailable = true },
                new Venue { VenueId = 2, VenueName = "The Rooftop Terrace", Location = "45 Skyline Avenue, Cape Town", Capacity = 200, Description = "An open-air rooftop venue with panoramic city views.", IsAvailable = true },
                new Venue { VenueId = 3, VenueName = "Conference Centre A", Location = "78 Business Park, Pretoria", Capacity = 300, Description = "State-of-the-art conference facilities for corporate events.", IsAvailable = false }
            );

            // Seed Events with event type
            modelBuilder.Entity<Event>().HasData(
                new Event { EventId = 1, EventName = "Annual Tech Summit 2025", StartDate = new DateTime(2025, 9, 10), EndDate = new DateTime(2025, 9, 12), EventTypeId = 1, Description = "A three-day summit bringing together tech leaders and innovators.", ImageUrl = "https://images.unsplash.com/photo-1540575467063-178a50c2df87?w=800" },
                new Event { EventId = 2, EventName = "Charity Gala Dinner", StartDate = new DateTime(2025, 10, 5), EndDate = new DateTime(2025, 10, 5), EventTypeId = 5, Description = "An elegant fundraising dinner supporting local communities.", ImageUrl = "https://images.unsplash.com/photo-1511795409834-ef04bbd61622?w=800" },
                new Event { EventId = 3, EventName = "Product Launch Expo", StartDate = new DateTime(2025, 11, 20), EndDate = new DateTime(2025, 11, 22), EventTypeId = 4, Description = "Showcase of groundbreaking new products from industry leaders.", ImageUrl = "https://images.unsplash.com/photo-1492684223066-81342ee5ff30?w=800" }
            );

            // Seed Bookings
            modelBuilder.Entity<Booking>().HasData(
                new Booking { BookingId = 1, BookingReference = "BK-2025-0001", VenueId = 1, EventId = 1, StartDate = new DateTime(2025, 9, 10), EndDate = new DateTime(2025, 9, 12), Notes = "AV equipment required. Catering arranged separately.", CreatedOn = new DateTime(2025, 1, 15) }
            );
        }
    }
}
