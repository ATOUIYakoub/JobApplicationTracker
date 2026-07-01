namespace JobApplicationTracker.Api.Models;

/// <summary>
/// Represents the stage of a job application in the hiring pipeline.
/// </summary>
public enum ApplicationStatus
{
    Applied = 0,
    PhoneScreen = 1,
    Interviewing = 2,
    OfferReceived = 3,
    Rejected = 4,
    Withdrawn = 5
}
