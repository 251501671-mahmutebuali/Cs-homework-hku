using System;

interface IPayable
{
    decimal Amount { get; }
    void Pay();
}

abstract class Payment : IPayable, IComparable<Payment>
{
    public decimal Amount { get; }
    public static decimal TotalPaid = 0;

    public Payment(decimal amount)
    {
        Amount = amount;
    }

    public abstract void Pay();

    public int CompareTo(Payment? p)
    {
        if (p == null)
        {
            return 1;
        }

        return Amount.CompareTo(p.Amount);
    }
}

class CreditCard : Payment
{
    public CreditCard(decimal amount) : base(amount)
    {
    }

    public override void Pay()
    {
        Console.WriteLine($"Credit Card payment: ${Amount}");
        TotalPaid += Amount;
    }
}

class Cash : Payment
{
    public Cash(decimal amount) : base(amount)
    {
    }

    public override void Pay()
    {
        Console.WriteLine($"Cash payment: ${Amount}");
        TotalPaid += Amount;
    }
}

class MobileWallet : Payment
{
    public MobileWallet(decimal amount) : base(amount)
    {
    }

    public override void Pay()
    {
        Console.WriteLine($"Mobile Wallet payment: ${Amount}");
        TotalPaid += Amount;
    }
}

class Program
{
    static void Main()
    {
        Payment[] p =
        {
            new CreditCard(100),
            new Cash(20),
            new MobileWallet(50)
        };

        Array.Sort(p);

        foreach (Payment x in p)
        {
            x.Pay();
        }

        Console.WriteLine($"Total Paid: ${Payment.TotalPaid}");
    }
}
