using Shop;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

LoyaltyCard olena = new LoyaltyCard("Елена");
GoldCard andriy = new GoldCard("Андрей");

LoyaltyCard[] cards = { olena, andriy };

foreach (LoyaltyCard card in cards)
{
    card.AddPurchase(12000);
    card.AddPurchase(2500);

    Console.WriteLine(card);
}

decimal orderTotal = 3000;

Console.WriteLine($"\nСумма заказа: {orderTotal} грн");
Console.Write("Сколько бонусов списать: ");

if (int.TryParse(Console.ReadLine(), out int amount))
{
    try
    {
        olena.Redeem(amount);

        Console.WriteLine($"Списано {amount} бонусов. " +
            $"К оплате: {orderTotal - amount} грн, " +
            $"остаток бонусов: {olena.Bonus}");
    }
    catch (NotEnoughBonusException ex)
    {
        Console.WriteLine(ex.Message);
        Console.WriteLine($"Можно списать не больше {ex.Available}");
    }
    catch (ArgumentOutOfRangeException ex)
    {
        Console.WriteLine(ex.Message);
    }
}
else
{
    Console.WriteLine("Нужно ввести целое число");
}

/*

    1. protected set позволяет изменять бонусы
       внутри базового класса и его наследников.
       При private set класс GoldCard не смог бы
       изменять Bonus напрямую.

    2. base.AddPurchase(sum) начисляет обычный 1 %.
       Затем GoldCard добавляет ещё 2 %.
       Так мы повторно используем готовый код.

    3. Потому что AddPurchase является виртуальным методом.
       Вызывается метод фактического объекта GoldCard,
       а не метод по типу переменной LoyaltyCard.
       Это полиморфизм.

    4. Потому что метод ToString переопределён.
       Вместо названия класса он возвращает
       имя владельца и количество бонусов.

    5. Message содержит текст сообщения, а Available
       хранит конкретное числовое значение.
       Его можно использовать в вычислениях
       и выводить без разбора строки Message.
*/