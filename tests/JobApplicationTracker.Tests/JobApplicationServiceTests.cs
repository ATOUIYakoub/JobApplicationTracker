using JobApplicationTracker.Api.Data;
using JobApplicationTracker.Api.Dtos;
using JobApplicationTracker.Api.Models;
using JobApplicationTracker.Api.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace JobApplicationTracker.Tests;

public class JobApplicationServiceTests
{
    private static AppDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    private static JobApplicationCreateDto SampleCreateDto(string company = "Acme Corp") => new(
        Company: company,
        Position: "Software Engineer",
        Location: "Remote",
        JobPostingUrl: "https://example.com/jobs/1",
        SalaryRange: "$90k-$110k",
        Notes: "Referred by a friend.",
        DateApplied: DateOnly.FromDateTime(DateTime.UtcNow)
    );

    [Fact]
    public async Task CreateAsync_PersistsApplicationWithAppliedStatusAndHistoryEntry()
    {
        await using var db = CreateInMemoryContext();
        var service = new JobApplicationService(db);

        var result = await service.CreateAsync(SampleCreateDto());

        Assert.Equal(ApplicationStatus.Applied, result.CurrentStatus);
        Assert.Single(result.StatusHistory);
        Assert.Equal(ApplicationStatus.Applied, result.StatusHistory[0].Status);
    }

    [Fact]
    public async Task GetAllAsync_FiltersByStatus()
    {
        await using var db = CreateInMemoryContext();
        var service = new JobApplicationService(db);

        var app1 = await service.CreateAsync(SampleCreateDto("Company A"));
        await service.CreateAsync(SampleCreateDto("Company B"));

        await service.UpdateStatusAsync(app1.Id, new StatusUpdateDto(ApplicationStatus.PhoneScreen, null));

        var phoneScreenApps = await service.GetAllAsync(ApplicationStatus.PhoneScreen);
        var appliedApps = await service.GetAllAsync(ApplicationStatus.Applied);

        Assert.Single(phoneScreenApps);
        Assert.Equal("Company A", phoneScreenApps[0].Company);
        Assert.Single(appliedApps);
        Assert.Equal("Company B", appliedApps[0].Company);
    }

    [Fact]
    public async Task UpdateStatusAsync_RejectsInvalidBackwardTransition()
    {
        await using var db = CreateInMemoryContext();
        var service = new JobApplicationService(db);

        var created = await service.CreateAsync(SampleCreateDto());
        await service.UpdateStatusAsync(created.Id, new StatusUpdateDto(ApplicationStatus.Interviewing, null));

        var (success, error) = await service.UpdateStatusAsync(
            created.Id, new StatusUpdateDto(ApplicationStatus.Applied, null));

        Assert.False(success);
        Assert.NotNull(error);

        var current = await service.GetByIdAsync(created.Id);
        Assert.Equal(ApplicationStatus.Interviewing, current!.CurrentStatus);
    }

    [Fact]
    public async Task UpdateStatusAsync_AppendsHistoryEntryOnValidTransition()
    {
        await using var db = CreateInMemoryContext();
        var service = new JobApplicationService(db);

        var created = await service.CreateAsync(SampleCreateDto());
        await service.UpdateStatusAsync(created.Id, new StatusUpdateDto(ApplicationStatus.PhoneScreen, "Recruiter called."));

        var updated = await service.GetByIdAsync(created.Id);

        Assert.Equal(ApplicationStatus.PhoneScreen, updated!.CurrentStatus);
        Assert.Equal(2, updated.StatusHistory.Count);
        Assert.Equal("Recruiter called.", updated.StatusHistory[^1].Note);
    }

    [Fact]
    public async Task DeleteAsync_RemovesApplicationAndReturnsTrue()
    {
        await using var db = CreateInMemoryContext();
        var service = new JobApplicationService(db);

        var created = await service.CreateAsync(SampleCreateDto());

        var deleted = await service.DeleteAsync(created.Id);
        var afterDelete = await service.GetByIdAsync(created.Id);

        Assert.True(deleted);
        Assert.Null(afterDelete);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalseForUnknownId()
    {
        await using var db = CreateInMemoryContext();
        var service = new JobApplicationService(db);

        var deleted = await service.DeleteAsync(999);

        Assert.False(deleted);
    }

    [Fact]
    public async Task GetStatsAsync_ComputesRatesAcrossApplications()
    {
        await using var db = CreateInMemoryContext();
        var service = new JobApplicationService(db);

        var a = await service.CreateAsync(SampleCreateDto("A"));
        var b = await service.CreateAsync(SampleCreateDto("B"));
        await service.CreateAsync(SampleCreateDto("C"));
        await service.CreateAsync(SampleCreateDto("D"));

        await service.UpdateStatusAsync(a.Id, new StatusUpdateDto(ApplicationStatus.Interviewing, null));
        await service.UpdateStatusAsync(b.Id, new StatusUpdateDto(ApplicationStatus.OfferReceived, null));

        var stats = await service.GetStatsAsync();

        Assert.Equal(4, stats.TotalApplications);
        Assert.Equal(50.0, stats.ResponseRatePercent); // 2 of 4 moved past "Applied"
        Assert.Equal(50.0, stats.InterviewRatePercent); // Interviewing + OfferReceived
        Assert.Equal(25.0, stats.OfferRatePercent);
    }
}
