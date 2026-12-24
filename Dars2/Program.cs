internal class Program
{
    private static void Main(string[] args)
    {
        try
        {
            decimal amount = 1500.00m;
            Console.WriteLine("Iltimos hurmatli mijoz mablag'ni kiriting.");
            Console.Write("Mablag'->: ");
            int sum = int.Parse(Console.ReadLine());
            int summa = sum;
            decimal foiz = sum * 1 / 100m;
            if (sum <= 0)
            {
                Console.WriteLine("Summa 0 dan katta bo'lishi kerak");
            }
            else if (sum + foiz > amount)
            {
                Console.WriteLine("Mablag' etarli emas");
            }
            else
            {
                int yuz = sum / 100;
                sum %= 100;
                int ellik = sum / 50;
                sum %= 50;
                int yigirma = sum / 20;
                sum %= 20;
                int on = sum % 10;
                sum %= 10;
                int qoldiq = sum % 10;
                Console.WriteLine("Client: Ali");
                Console.WriteLine($"Take: {summa}");
                Console.WriteLine($"100 x {yuz}");
                Console.WriteLine($"50 x {ellik}");
                Console.WriteLine($"20 x {yigirma}");
                Console.WriteLine($"10 x {on}");
                Console.WriteLine($"1 x {qoldiq}");
                Console.WriteLine($"Fee: {foiz}");
                Console.WriteLine($"Left in bank: {amount - summa - foiz}");
                Console.WriteLine($"Enough money {amount > (amount - sum - foiz)}");
            }
        }
        catch 
        {
            Console.WriteLine($"Xato: Faqat ATM sizga butun pul bera oladi!");
        }
    }
}