public class RunState
{
    public int RunCurrency { get; set; }
    public int Depth { get; set; }
    public float ElapsedTime { get; set; }

    public RunStatistics Statistics { get; } = new RunStatistics();

    public RunState()
    {
        RunCurrency = 0;
        Depth = 1;
        ElapsedTime = 0f;
    }
}
