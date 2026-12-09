[System.Serializable]
public class ActiveEffect
{
    public EffectConfig Config { get; private set; }

    public int StackCount { get; private set; }

    public ActiveEffect(EffectConfig config)
    {
        Config = config;
        StackCount = 1;
    }

    public void AddStack()
    {
        StackCount++;
    }
}
