using HabitTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace HabitTracker.Data;

public class HabitTrackerDbContext : DbContext
{
    public DbSet<TaskItem> Tasks { get; set; }
    public DbSet<UserStats> UserStats { get; set; }
    public DbSet<HabitLog> HabitLogs { get; set; }
    public DbSet<DailyNote> DailyNotes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=HabitTrackerDb;Trusted_Connection=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Seed initial UserStats if empty
        modelBuilder.Entity<UserStats>().HasData(
            new UserStats { Id = 1, CurrentXP = 0, Level = 1, Health = 100 }
        );
    }
}
