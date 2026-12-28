internal class Program
{
    private static void Main(string[] args)
    {
        try
        {
            Console.Write("Price: ");
            decimal price = decimal.Parse(Console.ReadLine());
            Console.Write("Count: ");
            int count = int.Parse(Console.ReadLine());
            if (count <= 0)
            {
                Console.WriteLine("Wrong count");
                return;
            }
            Console.Write("Pay with (1 or 2): ");
            int pay = int.Parse(Console.ReadLine());
            decimal total = price * count;
            decimal discount = 0;
            if (total > 500) 
                discount = (total * 10) / 100;
            string payment = pay switch
            {
                1 => "Cash",
                2 => "Card",
                _ => "Wrong payment"
            };
            Console.WriteLine($"Total: {total}");
            Console.WriteLine($"Discount: {discount}");
            Console.WriteLine($"To pay: {total - discount}");
            Console.WriteLine($"Payment: {payment}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Xato: {ex.Message}");
        }
    }
}