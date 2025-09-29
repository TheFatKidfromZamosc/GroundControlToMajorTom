namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ile wygenerować losowań?");
            // pobranie liczby losowań od użytkownika
            int n = Convert.ToInt32(Console.ReadLine());
            // tablica do przechowywania n losowań 6 liczb
            int[,] counts = new int[n, 6];
            // tablica do zliczania wystąpień każdej liczby od 1 do 49
            int[] numbers = new int[50];
            /******************************
                nazwa funkcji: brak
                opis funkcji : Funkcja generuje n losowań 6 liczb z zakresu 1-49 
                parametry : wejściowe: liczba naturalna n - liczba losowań do wygenerowania
                        wyjściowe: brak
                zwracana typ i opis: brak 
                autor: 06291402518
            ******************************/
            for (int i = 0; i < 50; i++)
            {
                numbers[i] = 0;
            }
            for (int i=0; i<n;i++)
            {
                // wygenerowanie nowej liczny jeżeli liczba już wystąpiła w danym losowaniu
                for (int j = 0; j < 6; j++)
                {
                    int number = new Random().Next(1, 49);
                    counts[i, j] = number;
                         for (int k = 0; k < 6; k++)
                    {
                        if (counts[i, j] == counts[i,k] && k != j)
                        { 
                            number = new Random().Next(1, 49);
                          counts[i, k] = number;  
                        }     
                    }

                    

                    }
            }

            /******************************
             nazwa funkcji: brak
             opis funkcji : funkcja zlicza wystąpienia każdej liczby w zakresie 1-49 
             parametry : wejściowe: brak
                     wyjściowe: brak
             zwracana typ i opis: brak 
             autor: 06291402518
            ******************************/
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < 6; j++)
                {
                    numbers[counts[i, j]]++;
                }
            }
            // wyświetlenie wyników losowań
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < 6; j++)
                {
                    Console.Write(counts[i, j] + " ");
                }
                Console.WriteLine();
            }
            // wyświetlenie liczby wystąpień każdej liczby od 1 do 49
            for (int num=1; num<50; num++)
            {
                Console.WriteLine("Wystapienie liczny "+num + " : " + numbers[num]);
            }
        }
    }
}
