using JobApplicationTracker.Api.Data;
using JobApplicationTracker.Api.Dtos;
using JobApplicationTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace JobApplicationTracker.Api.Services;

public class JobApplicationService : IJobApplicationService
{
    private readonly AppDbContext _db;

    public JobApplicationService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<JobApplicationResponseDto>> GetAllAsync(ApplicationStatus? statusFilter)
    {
        var query = _db.JobApplications
            .Include(j => j.StatusHistory)
            .AsQueryable();

        if (statusFilter.HasValue)
        {
            query = query.Where(j => j.CurrentStatus == statusFilter.Value);
        }

        var results = await query
            .OrderByDescending(j => j.DateApplied)
            .ToListAsync();

        return results.Select(JobApplicationResponseDto.FromEntity).ToList();
    }

    public async Task<JobApplicationResponseDto?> GetByIdAsync(int id)
    {
        var entity = await _db.JobApplications
            .Include(j => j.StatusHistory)
            .FirstOrDefaultAsync(j => j.Id == id);

        return entity is null ? null : JobApplicationResponseDto.FromEntity(entity);
    }

    public async Task<JobApplicationResponseDto> CreateAsync(JobApplicationCreateDto dto)
    {
        var now = DateTime.UtcNow;
        var entity = new JobApplication
        {
            Company = dto.Company,
            Position = dto.Position,
            Location = dto.Location,
            JobPostingUrl = dto.JobPostingUrl,
            SalaryRange = dto.SalaryRange,
            Notes = dto.Notes,
            DateApplied = dto.DateApplied,
            CurrentStatus = ApplicationStatus.Applied,
            CreatedAt = now,
            UpdatedAt = now,
            StatusHistory = new List<StatusHistoryEntry>
            {
                new() { Status = ApplicationStatus.Applied, ChangedAt = now, Note = "Application submitted." }
            }
        };

        _db.JobApplications.Add(entity);
        await _db.SaveChangesAsync();

        return JobApplicationResponseDto.FromEntity(entity);
    }

    public async Task<JobApplicationResponseDto?> UpdateAsync(int id, JobApplicationUpdateDto dto)
    {
        var entity = await _db.JobApplications
            .Include(j => j.StatusHistory)
            .FirstOrDefaultAsync(j => j.Id == id);

        if (entity is null)
        {
            return null;
        }

        entity.Company = dto.Company;
        entity.Position = dto.Position;
        entity.Location = dto.Location;
        entity.JobPostingUrl = dto.JobPostingUrl;
        entity.SalaryRange = dto.SalaryRange;
        entity.Notes = dto.Notes;
        entity.DateApplied = dto.DateApplied;
        entity.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        return JobApplicationResponseDto.FromEntity(entity);
    }

    public async Task<(bool Success, string? Error)> UpdateStatusAsync(int id, StatusUpdateDto dto)
    {
        var entity = await _db.JobApplications
            .Include(j => j.StatusHistory)
            .FirstOrDefaultAsync(j => j.Id == id);

        if (entity is null)
        {
            return (false, "Job application not found.");
        }

        if (!StatusTransitionRules.CanTransition(entity.CurrentStatus, dto.Status))
        {
            return (false, $"Cannot transition from {entity.CurrentStatus} to {dto.Status}.");
        }

        entity.CurrentStatus = dto.Status;
        entity.UpdatedAt = DateTime.UtcNow;
        entity.StatusHistory.Add(new StatusHistoryEntry
        {
            Status = dto.Status,
            ChangedAt = entity.UpdatedAt,
            Note = dto.Note
        });

        await _db.SaveChangesAsync();

        return (true, null);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _db.JobApplications.FindAsync(id);
        if (entity is null)
        {
            return false;
        }

        _db.JobApplications.Remove(entity);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<ApplicationStatsDto> GetStatsAsync()
    {
        var all = await _db.JobApplications.AsNoTracking().ToListAsync();
        var total = all.Count;

        var countByStatus = Enum.GetValues<ApplicationStatus>()
            .ToDictionary(s => s.ToString(), s => all.Count(a => a.CurrentStatus == s));

        double ResponseRate() => total == 0
            ? 0
            : Math.Round(100.0 * all.Count(a => a.CurrentStatus != ApplicationStatus.Applied) / total, 1);

        double InterviewRate() => total == 0
            ? 0
            : Math.Round(100.0 * all.Count(a =>
                a.CurrentStatus is ApplicationStatus.Interviewing or ApplicationStatus.OfferReceived) / total, 1);

        double OfferRate() => total == 0
            ? 0
            : Math.Round(100.0 * all.Count(a => a.CurrentStatus == ApplicationStatus.OfferReceived) / total, 1);

        return new ApplicationStatsDto(total, countByStatus, ResponseRate(), InterviewRate(), OfferRate());
    }
}
