namespace JobApplicationTracker.Api.Models;

/// <summary>
/// An audit record of a status change for a job application.
/// </summary>
public class StatusHistoryEntry
{
    public int Id { get; set; }

    public int JobApplicationId { get; set; }
    public JobApplication? JobApplication { get; set; }

    public ApplicationStatus Status { get; set; }

    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

    public string? Note { get; set; }
}
