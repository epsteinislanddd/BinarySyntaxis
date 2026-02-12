namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Vuvedete desetichno chislo: ");
            int n = int.Parse(Console.ReadLine());
            string binary = "";
            while (n > 0)
            {

                binary = (n % 2) + binary;
                n /= 2;
                {
                    Console.WriteLine($" Dvoichno: {binary}");
                }
            }
        }
    }
}
     
