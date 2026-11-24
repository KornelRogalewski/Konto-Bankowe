using System.Runtime.InteropServices;

namespace Konto_Bankowe
{
    internal class Program
    {
        static void Main(string[] args)
        {
            KontoBankowe kontoBankowe = new KontoBankowe();

            Automat automat = new Automat();
            Bankomat bankomat = new Bankomat();

            automat.WrzucMonety(kontoBankowe, "2");
            automat.WrzucMonety(kontoBankowe, "0.5");
            automat.WrzucMonety(kontoBankowe, "0,2");
            automat.WrzucMonety(kontoBankowe, "3");
            automat.WrzucMonety(kontoBankowe, "dwa");
            Console.WriteLine(kontoBankowe.StanKonta());
            Console.WriteLine(kontoBankowe.Numer());
            automat.PokazMonety();

            KontoBankowe kontoBankowe2 = new KontoBankowe();
            Console.WriteLine(kontoBankowe2.Numer());
            automat.WrzucMonety(kontoBankowe2, "5 2 abc 0.5 3");
            Console.WriteLine(kontoBankowe2.StanKonta());
            automat.PokazMonety();

            KontoBankowe kontoBankowe3 = new KontoBankowe();
            Console.WriteLine(kontoBankowe3.Numer());
            automat.WrzucMonety(kontoBankowe3, "2 2 2 2 2 2 2 2 2 2 2 2 2 2 2 2 2 2 2 2 2 2 2 2 2");
            Console.WriteLine(kontoBankowe3.StanKonta());
            automat.PokazMonety();

            bankomat.ZaladujMonety(2, 10);
            bankomat.ZaladujMonety(5, 7);
            bankomat.ZaladujMonety(0.2m, 5);
            bankomat.Wypłac(kontoBankowe3, 13);
            bankomat.Wypłac(kontoBankowe3, 100);
            bankomat.Wypłac(kontoBankowe2, 3);

            Console.WriteLine(kontoBankowe3.StanKonta());
            bankomat.PokazMonety();
        }
    }
}
