public class RunResult
{
    public int CompletedLevels { get; }
    public int EarnedCurrency { get; }
    public float ElapsedTime { get; }
    public int CleanedPiles { get; }
    public int CollectedItems { get; }

    public RunResult(RunState runState)
    {
        CompletedLevels = runState.Statistics.CompletedLevels;
        EarnedCurrency = runState.RunCurrency;
        ElapsedTime = runState.ElapsedTime;
        CleanedPiles = runState.Statistics.CleanedPiles;
        CollectedItems = runState.Statistics.CollectedItems;
    }
}
