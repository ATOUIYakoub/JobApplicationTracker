using System.ComponentModel.DataAnnotations;

namespace JobApplicationTracker.Api.Models;

/// <summary>
/// A single job application tracked by the user.
/// </summary>
public class JobApplication
{
    public int Id { get; set; }

    [Required, MaxLength(150)]
    public string Company { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Position { get; set; } = string.Empty;

    [MaxLength(150)]
    public string? Location { get; set; }

    [MaxLength(500)]
    public string? JobPostingUrl { get; set; }

    [MaxLength(100)]
    public string? SalaryRange { get; set; }

    [MaxLength(2000)]
    public string? Notes { get; set; }

    public ApplicationStatus CurrentStatus { get; set; } = ApplicationStatus.Applied;

    public DateOnly DateApplied { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public List<StatusHistoryEntry> StatusHistory { get; set; } = new();
}
