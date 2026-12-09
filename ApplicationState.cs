namespace WebProposal_Part1;

// One instance for the entire application, not one per user.
public class ApplicationState
{
    private int visits;
    public int CountVisit() { return Interlocked.Increment(ref visits); }
}
