using JobApplicationTracker.Api.Dtos;
using JobApplicationTracker.Api.Models;

namespace JobApplicationTracker.Api.Services;

public interface IJobApplicationService
{
    Task<List<JobApplicationResponseDto>> GetAllAsync(ApplicationStatus? statusFilter);
    Task<JobApplicationResponseDto?> GetByIdAsync(int id);
    Task<JobApplicationResponseDto> CreateAsync(JobApplicationCreateDto dto);
    Task<JobApplicationResponseDto?> UpdateAsync(int id, JobApplicationUpdateDto dto);
    Task<(bool Success, string? Error)> UpdateStatusAsync(int id, StatusUpdateDto dto);
    Task<bool> DeleteAsync(int id);
    Task<ApplicationStatsDto> GetStatsAsync();
}
