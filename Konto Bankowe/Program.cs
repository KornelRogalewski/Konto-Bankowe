using System.Runtime.InteropServices;

namespace Konto_Bankowe
{
    internal class Program // : Automat
    {
        //protected override string Nazwa
        //{
        //    get { return "Program"; }
        //}
        static void Main(string[] args)
        {
            KontoBankowe kontoBankowe = new KontoBankowe();

            Wplatomat wplatomat = new Wplatomat();
            Bankomat bankomat = new Bankomat();

            wplatomat.WrzucMonety(kontoBankowe, "2");
            wplatomat.WrzucMonety(kontoBankowe, "0.5");
            wplatomat.WrzucMonety(kontoBankowe, "0,2");
            wplatomat.WrzucMonety(kontoBankowe, "3");
            wplatomat.WrzucMonety(kontoBankowe, "dwa");
            Console.WriteLine(kontoBankowe.StanKonta());
            Console.WriteLine(kontoBankowe.Numer());
            wplatomat.PokazMonety();

            Console.WriteLine("\n ######################################################\n");

            KontoBankowe kontoBankowe2 = new KontoBankowe();
            Console.WriteLine(kontoBankowe2.Numer());
            wplatomat.WrzucMonety(kontoBankowe2, "5 2 abc 0.5 3");
            Console.WriteLine(kontoBankowe2.StanKonta());
            wplatomat.PokazMonety();

            Console.WriteLine("\n ######################################################\n");

            KontoBankowe kontoBankowe3 = new KontoBankowe();
            Console.WriteLine(kontoBankowe3.Numer());
            wplatomat.WrzucMonety(kontoBankowe3, "2 2 2 2 2 2 2 2 2 2 2 2 2 2 2 2 2 2 2 2 2 2 2 2 2");
            Console.WriteLine(kontoBankowe3.StanKonta());
            wplatomat.PokazMonety();

            Console.WriteLine("\n ######################################################\n");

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
