public class RunResult
{
    public int CompletedLevels { get; }
    public int EarnedCurrency { get; }
    public int CurrencyPenalty { get; }
    public int FinalCurrency { get; }

    public float ElapsedTime { get; }
    public int CleanedPiles { get; }
    public int ReceivedBuffs { get; }

    public RunResult(RunState runState, int currencyPenalty)
    {
        CompletedLevels = runState.Statistics.CompletedLevels;
        EarnedCurrency = runState.RunCurrency;
        CurrencyPenalty = currencyPenalty;
        FinalCurrency = EarnedCurrency - CurrencyPenalty;

        ElapsedTime = runState.ElapsedTime;
        CleanedPiles = runState.Statistics.CleanedPiles;
        ReceivedBuffs = runState.Statistics.ReceivedBuffs;
    }
}
