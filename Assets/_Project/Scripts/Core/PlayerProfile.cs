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
}
