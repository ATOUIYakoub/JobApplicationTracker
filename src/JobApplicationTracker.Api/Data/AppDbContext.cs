using JobApplicationTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace JobApplicationTracker.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<JobApplication> JobApplications => Set<JobApplication>();
    public DbSet<StatusHistoryEntry> StatusHistoryEntries => Set<StatusHistoryEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<JobApplication>()
            .HasMany(j => j.StatusHistory)
            .WithOne(h => h.JobApplication)
            .HasForeignKey(h => h.JobApplicationId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<JobApplication>()
            .Property(j => j.CurrentStatus)
            .HasConversion<string>();

        modelBuilder.Entity<StatusHistoryEntry>()
            .Property(h => h.Status)
            .HasConversion<string>();
    }
}
