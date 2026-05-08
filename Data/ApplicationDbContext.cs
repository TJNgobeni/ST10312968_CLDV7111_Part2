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
        public DbSet<Booking> Bookings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Venue)
                .WithMany(v => v.Bookings)
                .HasForeignKey(b => b.VenueId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Event)
                .WithMany(e => e.Bookings)
                .HasForeignKey(b => b.EventId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>()
                .HasIndex(b => b.BookingReference)
                .IsUnique();

            // Seed Venues
            modelBuilder.Entity<Venue>().HasData(
                new Venue { VenueId = 1, VenueName = "Grand Ballroom", Location = "123 Main Street, Johannesburg", Capacity = 500, Description = "A stunning ballroom perfect for gala dinners and large celebrations.", ImageUrl = "https://images.unsplash.com/photo-1519167758481-83f550bb49b3?w=800" },
                new Venue { VenueId = 2, VenueName = "The Rooftop Terrace", Location = "45 Skyline Avenue, Cape Town", Capacity = 200, Description = "An open-air rooftop venue with panoramic city views.", ImageUrl = "https://images.unsplash.com/photo-1533174072545-7a4b6ad7a6c3?w=800" },
                new Venue { VenueId = 3, VenueName = "Conference Centre A", Location = "78 Business Park, Pretoria", Capacity = 300, Description = "State-of-the-art conference facilities for corporate events.", ImageUrl = "https://images.unsplash.com/photo-1497366216548-37526070297c?w=800" }
            );

            // Seed Events
            modelBuilder.Entity<Event>().HasData(
                new Event { EventId = 1, EventName = "Annual Tech Summit 2025", StartDate = new DateTime(2025, 9, 10), EndDate = new DateTime(2025, 9, 12), Description = "A three-day summit bringing together tech leaders and innovators.", ImageUrl = "https://images.unsplash.com/photo-1540575467063-178a50c2df87?w=800" },
                new Event { EventId = 2, EventName = "Charity Gala Dinner", StartDate = new DateTime(2025, 10, 5), EndDate = new DateTime(2025, 10, 5), Description = "An elegant fundraising dinner supporting local communities.", ImageUrl = "https://images.unsplash.com/photo-1511795409834-ef04bbd61622?w=800" },
                new Event { EventId = 3, EventName = "Product Launch Expo", StartDate = new DateTime(2025, 11, 20), EndDate = new DateTime(2025, 11, 22), Description = "Showcase of groundbreaking new products from industry leaders.", ImageUrl = "https://images.unsplash.com/photo-1492684223066-81342ee5ff30?w=800" }
            );

            // Seed Bookings
            modelBuilder.Entity<Booking>().HasData(
                new Booking { BookingId = 1, BookingReference = "BK-2025-0001", VenueId = 1, EventId = 1, StartDate = new DateTime(2025, 9, 10), EndDate = new DateTime(2025, 9, 12), Notes = "AV equipment required. Catering arranged separately.", CreatedOn = new DateTime(2025, 1, 15) }
            );
        }
    }
}
