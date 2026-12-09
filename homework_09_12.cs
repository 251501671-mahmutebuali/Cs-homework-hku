using System;
using System.Globalization;
using System.Text;

class Loan : IComparable<Loan>
{
    public string Title { get; set; }
    public string Member { get; set; }
    public DateTime LoanDate { get; set; }
    public DateTime DueDate => LoanDate.AddDays(14);

    public Loan(string title, string member, DateTime date)
    {
        Title = title;
        Member = member;
        LoanDate = date;
    }

    public int CompareTo(Loan? other)
    {
        if (other == null)
        {
            return 1;
        }
        return DueDate.CompareTo(other.DueDate);
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Enter member name: ");
        string member = (Console.ReadLine() ?? "").Trim();

        Console.Write("Enter book title: ");
        string title = (Console.ReadLine() ?? "").Trim();

        Console.Write("Enter book code: ");
        string code = (Console.ReadLine() ?? "").Trim();
        string[] parts = code.Split('-');

        if (!code.StartsWith("LIB-") || parts.Length != 3)
        {
            Console.WriteLine("Invalid book code");
            return;
        }

        Loan x = new Loan(title, member, DateTime.Today);

        Console.WriteLine($"Loan date: {x.LoanDate:dd.MM.yyyy}");
        Console.WriteLine($"Due date: {x.DueDate:dd.MM.yyyy}");
        Console.Write("Enter return date (dd.MM.yyyy): ");
        string text = (Console.ReadLine() ?? "").Trim();

        if (!DateTime.TryParseExact(text, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime returnDate))
        {
            Console.WriteLine("Invalid return date");
            return;
        }

        int days = (returnDate - x.DueDate).Days;
        if (days < 0)
        {
            days = 0;
        }

        int fee = days * 5;

        StringBuilder receipt = new StringBuilder();
        receipt.AppendLine("Library Receipt");
        receipt.AppendLine($"Member: {x.Member}");
        receipt.AppendLine($"Book: {x.Title}");
        receipt.AppendLine($"Book code: {code}");
        receipt.AppendLine($"Loan date: {x.LoanDate:dd.MM.yyyy}");
        receipt.AppendLine($"Due date: {x.DueDate:dd.MM.yyyy}");
        receipt.AppendLine($"Return date: {returnDate:dd.MM.yyyy}");
        receipt.AppendLine($"Late days: {days}");
        receipt.AppendLine($"Late fee: {fee} TL");

        Console.WriteLine();
        Console.WriteLine(receipt.ToString());

        Loan[] loans =
        {
            x,
            new Loan("The Hobbit", "Ali", DateTime.Today.AddDays(-5)),
            new Loan("1984", "Ahmet", DateTime.Today.AddDays(-2))
        };

        Array.Sort(loans);
        Console.WriteLine("Loans sorted by due date:");
        foreach (Loan y in loans)
        {
            Console.WriteLine($"{y.Title} - {y.DueDate:dd.MM.yyyy}");
        }
    }
}
