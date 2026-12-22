internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Umumiy chikingiz.");
        decimal non = 3.5m;
        decimal shir = 12.00m;
        int taxfif = 10;
        decimal sum = 50.00m;
        decimal foiz = ((non * 4) * taxfif) / 100;
        decimal foiz2 = ((shir * 2) * taxfif) / 100;
        Console.WriteLine("Customer: Ali");
        Console.WriteLine($"Bread: {non * 4}");
        Console.WriteLine($"Milk: {shir * 2}");
        decimal total = (non * 4) + (shir * 2);
        Console.WriteLine($"Total: {non * 4 + shir * 2}");
        Console.WriteLine($"Discount: {total * taxfif / 100}");
        Console.WriteLine($"To Pay: {total - (total * taxfif / 100)}");
        Console.WriteLine($"Change: {sum = sum - (total - (total * taxfif / 100))}");
        Console.WriteLine($"Enough money: {50.00m >= sum}");
    }
}