namespace Shop;

internal class NotEnoughBonusException : Exception
{
    public decimal Available { get; }

    public NotEnoughBonusException(decimal available, decimal requested)
        : base($"Недостаточно бонусов: есть {available}, нужно {requested}")
    {
        this.Available = available;
    }
}