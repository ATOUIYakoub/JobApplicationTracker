using JobApplicationTracker.Api.Models;
using JobApplicationTracker.Api.Services;
using Xunit;

namespace JobApplicationTracker.Tests;

public class StatusTransitionRulesTests
{
    [Theory]
    [InlineData(ApplicationStatus.Applied, ApplicationStatus.PhoneScreen, true)]
    [InlineData(ApplicationStatus.PhoneScreen, ApplicationStatus.Interviewing, true)]
    [InlineData(ApplicationStatus.Interviewing, ApplicationStatus.OfferReceived, true)]
    [InlineData(ApplicationStatus.Applied, ApplicationStatus.OfferReceived, true)]
    public void CanTransition_AllowsForwardMovementThroughPipeline(
        ApplicationStatus from, ApplicationStatus to, bool expected)
    {
        Assert.Equal(expected, StatusTransitionRules.CanTransition(from, to));
    }

    [Theory]
    [InlineData(ApplicationStatus.Interviewing, ApplicationStatus.Applied)]
    [InlineData(ApplicationStatus.OfferReceived, ApplicationStatus.PhoneScreen)]
    public void CanTransition_DisallowsBackwardMovement(ApplicationStatus from, ApplicationStatus to)
    {
        Assert.False(StatusTransitionRules.CanTransition(from, to));
    }

    [Theory]
    [InlineData(ApplicationStatus.Applied)]
    [InlineData(ApplicationStatus.PhoneScreen)]
    [InlineData(ApplicationStatus.Interviewing)]
    public void CanTransition_AllowsMovingToRejectedFromAnyActiveStatus(ApplicationStatus from)
    {
        Assert.True(StatusTransitionRules.CanTransition(from, ApplicationStatus.Rejected));
    }

    [Theory]
    [InlineData(ApplicationStatus.Rejected, ApplicationStatus.Applied)]
    [InlineData(ApplicationStatus.Rejected, ApplicationStatus.Interviewing)]
    [InlineData(ApplicationStatus.Withdrawn, ApplicationStatus.PhoneScreen)]
    public void CanTransition_DisallowsLeavingTerminalStates(ApplicationStatus from, ApplicationStatus to)
    {
        Assert.False(StatusTransitionRules.CanTransition(from, to));
    }

    [Fact]
    public void CanTransition_AllowsStayingInSameStatus()
    {
        Assert.True(StatusTransitionRules.CanTransition(ApplicationStatus.Interviewing, ApplicationStatus.Interviewing));
    }

    [Theory]
    [InlineData(ApplicationStatus.Rejected, true)]
    [InlineData(ApplicationStatus.Withdrawn, true)]
    [InlineData(ApplicationStatus.Applied, false)]
    [InlineData(ApplicationStatus.OfferReceived, false)]
    public void IsTerminal_ReturnsExpectedResult(ApplicationStatus status, bool expected)
    {
        Assert.Equal(expected, StatusTransitionRules.IsTerminal(status));
    }
}
