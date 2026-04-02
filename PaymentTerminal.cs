using System;

namespace day_5;

public class PaymentTerminal
{

    public double Money { get; private set; }
    public int CoffeeCount { get; private set; }
    public int LunchCount { get; private set; }

    public PaymentTerminal()
    {
        Money = 0;
        CoffeeCount = 0;
        LunchCount = 0;
    }

    public void DrinkCoffee(double cash)
    {
        double coffeePrice = 2.50;
        if (cash >= coffeePrice)
        {
            Money += coffeePrice;
            CoffeeCount++;
            Console.WriteLine($"Change: {cash - coffeePrice}");
        }
        else
        {
            Console.WriteLine("Not enough money");
        }
    }

    public void EatLunch(double cash)
    {
        double lunchPrice = 5.50;
        if (cash >= lunchPrice)
        {
            Money += lunchPrice;
            LunchCount++;
            Console.WriteLine($"Change: {cash - lunchPrice}");
        }
        else
        {
            Console.WriteLine("Not enough money");
        }
    }
}

