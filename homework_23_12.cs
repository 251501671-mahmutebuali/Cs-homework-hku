using System;
using System.Collections.Generic;

class InsufficientBalanceException : Exception
{
    public InsufficientBalanceException() : base("Insufficient balance!")
    {
    }
}

class Account
{
    public string Owner { get; set; }
    public decimal Balance { get; private set; }
    public DateTime OpenedOn { get; private set; }

    private List<string> transactions = new List<string>();

    public Account(string owner)
    {
        Owner = owner;
        Balance = 0;
        OpenedOn = DateTime.Now;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than 0");
        }

        Balance += amount;
        transactions.Add($"{DateTime.Now:dd.MM.yyyy HH:mm} - Deposit: {amount}");
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than 0");
        }

        if (amount > Balance)
        {
            throw new InsufficientBalanceException();
        }

        Balance -= amount;
        transactions.Add($"{DateTime.Now:dd.MM.yyyy HH:mm} - Withdraw: {amount}");
    }

    public void Statement()
    {
        Console.WriteLine($"Owner: {Owner}");
        Console.WriteLine($"Balance: {Balance}");
        Console.WriteLine($"Opened on: {OpenedOn:dd.MM.yyyy HH:mm}");

        foreach (string x in transactions)
        {
            Console.WriteLine(x);
        }

        TimeSpan days = DateTime.Now - OpenedOn;
        Console.WriteLine($"Days open: {days.Days}");
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Enter owner name: ");
        Account a = new Account(Console.ReadLine() ?? "");

        while (true)
        {
            Console.WriteLine("\n1 Deposit\n2 Withdraw\n3 Statement\n0 Exit");
            Console.Write("Choose: ");
            string x = Console.ReadLine() ?? "0";

            if (x == "0")
            {
                break;
            }

            if (x == "3")
            {
                a.Statement();
            }
            else if (x == "1" || x == "2")
            {
                try
                {
                    Console.Write("Enter amount: ");
                    decimal amount;
                    if (!decimal.TryParse(Console.ReadLine(), out amount))
                    {
                        Console.WriteLine("Invalid amount!");
                        continue;
                    }

                    if (x == "1")
                    {
                        a.Deposit(amount);
                    }
                    else
                    {
                        a.Withdraw(amount);
                    }

                    Console.WriteLine($"Balance: {a.Balance}");
                }
                catch (ArgumentOutOfRangeException)
                {
                    Console.WriteLine("Amount must be greater than 0");
                }
                catch (InsufficientBalanceException)
                {
                    Console.WriteLine("Insufficient balance!");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Amount is too large!");
                }
                finally
                {
                    Console.WriteLine("Transaction finished");
                }
            }
            else
            {
                Console.WriteLine("Invalid choice!");
            }
        }
    }
}
