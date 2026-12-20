using System.Collections.Generic;

public class PlayerProfile
{
    public int Coins { get; private set; }

    public int Reputation { get; private set; }

    public Inventory Inventory { get; }

    public PlayerProfile()
    {
        Coins = 0;
        Reputation = 0;
        Inventory = new Inventory();
    }

    private readonly Dictionary<TalentType, int> talentLevels =
        new Dictionary<TalentType, int>();

    public bool TrySpendCoins(int amount)
    {
        if (amount <= 0 || Coins < amount)
            return false;

        Coins -= amount;
        return true;
    }

    public void AddCoins(int amount)
    {
        if (amount <= 0)
            return;

        Coins += amount;
    }

    public void AddReputation(int amount)
    {
        if (amount <= 0)
            return;

        Reputation += amount;
    }

    public int GetTalentLevel(TalentType type)
    {
        return talentLevels.TryGetValue(type, out int level)
            ? level
            : 0;
    }

    public void SetTalentLevel(TalentType type, int level)
    {
        if (level < 0)
            return;

        if (level == 0)
        {
            talentLevels.Remove(type);
            return;
        }

        talentLevels[type] = level;
    }
}
