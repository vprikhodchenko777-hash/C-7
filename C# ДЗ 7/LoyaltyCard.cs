namespace Shop;

internal class LoyaltyCard
{
    public string Owner { get; }
    public decimal Bonus { get; protected set; }

    public LoyaltyCard(string owner)
    {
        this.Owner = owner;
    }

    public virtual void AddPurchase(decimal sum)
    {
        this.Bonus += sum / 100;
    }

    public void Redeem(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(amount),
                "Количество бонусов должно быть больше 0");
        }

        if (amount > this.Bonus)
        {
            throw new NotEnoughBonusException(this.Bonus, amount);
        }

        this.Bonus -= amount;
    }

    public override string ToString()
        => $"{this.Owner}: {this.Bonus} бонусов";
}