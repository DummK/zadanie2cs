using System.ComponentModel;

namespace zadanie2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Podaj swoje imię: ");
            String name = Console.ReadLine();

            Console.WriteLine("Podaj liczbe: ");
            String amount = Console.ReadLine();

            if (int.Parse(amount) >= 0 && int.Parse(amount) <= 9)
            {
                amount = "0" + amount;
            }

            Console.WriteLine("Użytkownik " + name + " ma " + amount + " wiadomości");
        }
    }
}
