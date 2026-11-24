using System;
using System.Collections.Generic;
using System.Text;

namespace Konto_Bankowe
{
    internal class Bankomat
    {
        private Dictionary<decimal, int> _iloscMonet = new Dictionary<decimal, int>
        {
            { 5, 0 },
            { 2, 0 },
            { 1, 0 },
            { 0.5m, 0 },
            { 0.2m, 0 },
            { 0.1m, 0 }
        };

        public void ZaladujMonety(decimal nominal, int ilosc)
        {
            if (_iloscMonet.ContainsKey(nominal))
            {
                _iloscMonet[nominal] += ilosc;
                Console.WriteLine($"Załadowano {ilosc} monet o nominale {nominal} zł.");
            }
            else
            {
                Console.WriteLine($"Nominał {nominal} zł nie jest obsługiwany przez bankomat.");
            }
        }
        public void Wypłac(KontoBankowe konto, decimal kwota)
        {
            if (kwota > konto.Saldo)
            {
                Console.WriteLine("Nie można wypłacić więcej niż wynosi saldo konta.");
                return;
            }
            else
            {
                decimal wartosc;
                wartosc = (_iloscMonet[5] * 5) + (_iloscMonet[2] * 2) + (_iloscMonet[1] * 1) + (_iloscMonet[0.5m] * 0.5m) + (_iloscMonet[0.2m] * 0.2m) + (_iloscMonet[0.1m] * 0.1m);

                if (kwota > wartosc)
                {
                    Console.WriteLine("Nie można wypłacić więcej niż wynosi wartość wszystkich załadowanych monet.");
                    return;
                }
                else
                {
                    decimal kwotaDoWypłaty = kwota;
                    int ilosc5 = _iloscMonet[5];
                    int ilosc2 = _iloscMonet[2];
                    int ilosc1 = _iloscMonet[1];
                    int ilosc05 = _iloscMonet[0.5m];
                    int ilosc02 = _iloscMonet[0.2m];
                    int ilosc01 = _iloscMonet[0.1m];

                    while (kwotaDoWypłaty > 0)
                    {
                        if (kwotaDoWypłaty >= 5 && ilosc5 > 0)
                        {
                            kwotaDoWypłaty -= 5;
                            ilosc5--;
                        }
                        else if (kwotaDoWypłaty >= 2 && ilosc2 > 0)
                        {
                            kwotaDoWypłaty -= 2;
                            ilosc2--;
                        }
                        else if (kwotaDoWypłaty >= 1 && ilosc1 > 0)
                        {
                            kwotaDoWypłaty -= 1;
                            ilosc1--;
                        }
                        else if (kwotaDoWypłaty >= 0.5m && ilosc05 > 0)
                        {
                            kwotaDoWypłaty -= 0.5m;
                            ilosc05--;
                        }
                        else if (kwotaDoWypłaty >= 0.2m && ilosc02 > 0)
                        {
                            kwotaDoWypłaty -= 0.2m;
                            ilosc02--;
                        }
                        else if (kwotaDoWypłaty >= 0.1m && ilosc01 > 0)
                        {
                            kwotaDoWypłaty -= 0.1m;
                            ilosc01--;
                        }
                        else
                        {
                            Console.WriteLine("Nie można wypłacić żądanej kwoty z powodu braku odpowiednich monet.");
                            return;
                        }
                    }
                    // Console.WriteLine($"debug: Wypłacono {kwota - kwotaDoWypłaty}, ilosc wyplaconych monet 5 = {_iloscMonet[5] - ilosc5}, 2 = {_iloscMonet[2] - ilosc2}, 1 = {_iloscMonet[1] - ilosc1}, 0.5 = {_iloscMonet[0.5m] - ilosc05}, 0.2 = {_iloscMonet[0.2m] - ilosc02}, 0.1 = {_iloscMonet[0.1m] - ilosc01}");
                    if (kwotaDoWypłaty == 0)
                    {
                        konto.Wyplac(kwota);
                        _iloscMonet[5] = ilosc5;
                        _iloscMonet[2] = ilosc2;
                        _iloscMonet[1] = ilosc1;
                        _iloscMonet[0.5m] = ilosc05;
                        _iloscMonet[0.2m] = ilosc02;
                        _iloscMonet[0.1m] = ilosc01;
                        Console.WriteLine($"Wypłacono {kwota} zł.");
                    }
                }
            }
        }
        public void PokazMonety()
        {
            Console.WriteLine($"Ilość załadowanych monet 5 zł: {_iloscMonet[5]}");
            Console.WriteLine($"Ilość załadowanych monet 2 zł: {_iloscMonet[2]}");
            Console.WriteLine($"Ilość załadowanych monet 1 zł: {_iloscMonet[1]}");
            Console.WriteLine($"Ilość załadowanych monet 0,50 zł: {_iloscMonet[0.5m]}");
            Console.WriteLine($"Ilość załadowanych monet 0,20 zł: {_iloscMonet[0.2m]}");
            Console.WriteLine($"Ilość załadowanych monet 0,10 zł: {_iloscMonet[0.1m]}");
            decimal wartosc;
            wartosc = (_iloscMonet[5] * 5) + (_iloscMonet[2] * 2) + (_iloscMonet[1] * 1) + (_iloscMonet[0.5m] * 0.5m) + (_iloscMonet[0.2m] * 0.2m) + (_iloscMonet[0.1m] * 0.1m);
            Console.WriteLine($"Wartość wszystkich załadowanych monet: {wartosc} zł");
        }
    }
}
