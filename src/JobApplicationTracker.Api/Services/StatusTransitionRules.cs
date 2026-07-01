using JobApplicationTracker.Api.Models;

namespace JobApplicationTracker.Api.Services;

/// <summary>
/// Encodes the allowed transitions between application statuses.
/// Rejected and Withdrawn are terminal states: once an application
/// reaches one of them it cannot move back into the active pipeline.
/// </summary>
public static class StatusTransitionRules
{
    private static readonly HashSet<ApplicationStatus> TerminalStates = new()
    {
        ApplicationStatus.Rejected,
        ApplicationStatus.Withdrawn
    };

    public static bool IsTerminal(ApplicationStatus status) => TerminalStates.Contains(status);

    public static bool CanTransition(ApplicationStatus from, ApplicationStatus to)
    {
        // Staying in the same status is always allowed (e.g. adding a note).
        if (from == to)
        {
            return true;
        }

        // Once terminal, an application cannot re-enter the active pipeline.
        if (IsTerminal(from))
        {
            return false;
        }

        // Any active status can move to Rejected or Withdrawn at any time.
        if (IsTerminal(to))
        {
            return true;
        }

        // Otherwise, only forward movement through the pipeline is allowed.
        return to > from;
    }
}
