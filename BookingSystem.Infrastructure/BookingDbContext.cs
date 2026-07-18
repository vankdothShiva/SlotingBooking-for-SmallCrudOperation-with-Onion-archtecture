using BookingSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;

namespace BookingSystem.Infrastructure
{
    // EF Core DbContext that manages Booking and BookingSlot entities
    public class BookingDbContext : DbContext
    {
        // Constructor accepting DbContextOptions for DI configuration
        public BookingDbContext(DbContextOptions<BookingDbContext> options) : base(options)
        {
        }

        // DbSet for slots
        public DbSet<BookingSlot> BookingSlots { get; set; }

        // DbSet for bookings
        public DbSet<Booking> Bookings { get; set; }

        // Configure model and seed data
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure BookingSlot table
            modelBuilder.Entity<BookingSlot>(entity =>
            {
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("GETUTCDATE()");
                entity.HasIndex(e => new { e.SlotDate, e.StartTime, e.EndTime });
            });

            // Configure Booking table
            modelBuilder.Entity<Booking>(entity =>
            {
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.Status).HasMaxLength(32);
                entity.HasOne(e => e.BookingSlot).WithMany().HasForeignKey(e => e.BookingSlotId).OnDelete(DeleteBehavior.Cascade);
            });

            // Seed 20 booking slots for initial data
            var slots = new System.Collections.Generic.List<BookingSlot>();
            var startDate = DateTime.UtcNow.Date;
            var idSeed = 1;
            for (int d = 0; d < 10; d++)
            {
                for (int s = 9; s < 11; s++) // two slots per day as example
                {
                    slots.Add(new BookingSlot
                    {
                        Id = Guid.NewGuid(),
                        SlotDate = startDate.AddDays(d),
                        StartTime = TimeSpan.FromHours(s),
                        EndTime = TimeSpan.FromHours(s + 1),
                        IsBooked = false,
                        CreatedDate = DateTime.UtcNow
                    });
                    idSeed++;
                }
            }

            modelBuilder.Entity<BookingSlot>().HasData(slots);
        }
    }
}
