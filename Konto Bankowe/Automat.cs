using System;
using System.Collections.Generic;
using System.Text;

namespace Konto_Bankowe
{
    internal abstract class Automat
    {
        protected abstract string Nazwa { get; }
        protected readonly decimal[] _przyjmowaneMonety = new decimal[] { 5, 2, 1, 0.5m, 0.2m, 0.1m };
        protected readonly Dictionary<decimal, int> _iloscMonet = new Dictionary<decimal, int>
        {
            { 5, 0 },
            { 2, 0 },
            { 1, 0 },
            { 0.5m, 0 },
            { 0.2m, 0 },
            { 0.1m, 0 }
        };
        
        public void PokazMonety()
        {
            Console.WriteLine($"Ilość monet 5 zł: {_iloscMonet[5]}");
            Console.WriteLine($"Ilość monet 2 zł: {_iloscMonet[2]}");
            Console.WriteLine($"Ilość monet 1 zł: {_iloscMonet[1]}");
            Console.WriteLine($"Ilość monet 0,50 zł: {_iloscMonet[0.5m]}");
            Console.WriteLine($"Ilość monet 0,20 zł: {_iloscMonet[0.2m]}");
            Console.WriteLine($"Ilość monet 0,10 zł: {_iloscMonet[0.1m]}");
            decimal wartosc;
            wartosc = (_iloscMonet[5] * 5) + (_iloscMonet[2] * 2) + (_iloscMonet[1] * 1) + (_iloscMonet[0.5m] * 0.5m) + (_iloscMonet[0.2m] * 0.2m) + (_iloscMonet[0.1m] * 0.1m);
            Console.WriteLine($"Wartość wszystkich monet: {wartosc} zł");
        }

        //public string HistoriaWplat()
        //{

        //}
    }
}
