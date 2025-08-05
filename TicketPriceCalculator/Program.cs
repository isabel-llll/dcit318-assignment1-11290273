using System;

class TicketPriceCalculator
{
    static void Main()
    {
        Console.Write("Enter your age: ");
        int age = int.Parse(Console.ReadLine());

        double price = (age <= 12 || age >= 65) ? 7.00 : 10.00;
        Console.WriteLine("Ticket Price: GHC" + price);
    }
}

