namespace Shop;

internal class GoldCard : LoyaltyCard
{
    public GoldCard(string owner) : base(owner)
    {
    }

    public override void AddPurchase(decimal sum)
    {
        base.AddPurchase(sum);
        this.Bonus += sum * 2 / 100;
    }

    public override string ToString()
        => base.ToString() + " (золотая карта)";
}