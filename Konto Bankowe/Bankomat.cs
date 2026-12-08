using System;
using System.Collections.Generic;
using System.Text;

namespace Konto_Bankowe
{
    internal class Bankomat : Automat
    {
        protected override string Nazwa
        {
            get { return "Bankomat"; }
        }

        public void ZaladujMonety(decimal nominal, int ilosc)
        {
            if (_iloscMonet.ContainsKey(nominal))
            {
                if (_iloscMonet[nominal] < 10)
                {
                    _iloscMonet[nominal] += ilosc;
                    Console.WriteLine($"Załadowano {ilosc} monet o nominale {nominal} zł.");
                }
                else
                {
                    Console.WriteLine($"Nie można załadować więcej niż 10 monet o nominale {nominal} zł.");
                }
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
    }
}
