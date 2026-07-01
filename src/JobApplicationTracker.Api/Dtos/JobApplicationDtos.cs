using System.ComponentModel.DataAnnotations;
using JobApplicationTracker.Api.Models;

namespace JobApplicationTracker.Api.Dtos;

public record JobApplicationCreateDto(
    [Required, MaxLength(150)] string Company,
    [Required, MaxLength(150)] string Position,
    [MaxLength(150)] string? Location,
    [MaxLength(500)] string? JobPostingUrl,
    [MaxLength(100)] string? SalaryRange,
    [MaxLength(2000)] string? Notes,
    DateOnly DateApplied
);

public record JobApplicationUpdateDto(
    [Required, MaxLength(150)] string Company,
    [Required, MaxLength(150)] string Position,
    [MaxLength(150)] string? Location,
    [MaxLength(500)] string? JobPostingUrl,
    [MaxLength(100)] string? SalaryRange,
    [MaxLength(2000)] string? Notes,
    DateOnly DateApplied
);

public record StatusUpdateDto(
    [Required] ApplicationStatus Status,
    [MaxLength(500)] string? Note
);

public record StatusHistoryEntryDto(
    ApplicationStatus Status,
    DateTime ChangedAt,
    string? Note
);

public record JobApplicationResponseDto(
    int Id,
    string Company,
    string Position,
    string? Location,
    string? JobPostingUrl,
    string? SalaryRange,
    string? Notes,
    ApplicationStatus CurrentStatus,
    DateOnly DateApplied,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    List<StatusHistoryEntryDto> StatusHistory
)
{
    public static JobApplicationResponseDto FromEntity(JobApplication entity) => new(
        entity.Id,
        entity.Company,
        entity.Position,
        entity.Location,
        entity.JobPostingUrl,
        entity.SalaryRange,
        entity.Notes,
        entity.CurrentStatus,
        entity.DateApplied,
        entity.CreatedAt,
        entity.UpdatedAt,
        entity.StatusHistory
            .OrderBy(h => h.ChangedAt)
            .Select(h => new StatusHistoryEntryDto(h.Status, h.ChangedAt, h.Note))
            .ToList()
    );
}

public record ApplicationStatsDto(
    int TotalApplications,
    Dictionary<string, int> CountByStatus,
    double ResponseRatePercent,
    double InterviewRatePercent,
    double OfferRatePercent
);
