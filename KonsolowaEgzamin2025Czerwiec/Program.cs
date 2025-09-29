namespace KonsolowaEgzamin2025Czerwiec
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ile wygenerować losowań?");
            int liczbaLosowan = Convert.ToInt32(Console.ReadLine());

            int[,] zestaw = new int[liczbaLosowan, 6];

            uzupelnijZestawy(zestaw);
            wyswietlZestawy(zestaw);
            zliczWystapienia(zestaw);
        }

        //**************************
        //nazwa funkcji: uzupelnijZestawy
        //opis funkcji: uzupełnia tablicę dwuwymiarową pseudolosowymi liczbami z zakresu <1, 49>
        //parametry: zestaw - tablica dwuwymiarowa
        //zwracany typ i opis: brak
        //autor: Paweł
        //**************************
        private static void uzupelnijZestawy(int[,] zestaw)
        {
            Random random = new Random();
            for (int i = 0; i < zestaw.GetLength(0); i++)
            {
                for (int j = 0; j < 6; j++)
                {
                    zestaw[i, j] = random.Next(1, 50);
                }
            }
        }

        //**************************
        //nazwa funkcji: wyswietlZestawy
        //opis funkcji: wyświetla zestawy losowań z tablicy dwuwymiarowej
        //parametry: zestaw - tablica dwuwymiarowa
        //zwracany typ i opis: brak
        //autor: Paweł
        //**************************
        private static void wyswietlZestawy(int[,] zestaw)
        {
            Console.WriteLine("Zestawy wylosowanych liczb:");
            for (int i = 0; i < zestaw.GetLength(0); i++)
            {
                Console.Write($"Losowanie {i + 1}: ");
                for (int j = 0; j < 6; j++)
                {
                    Console.Write(zestaw[i, j] + " ");
                }
                Console.WriteLine();
            }
        }

        //**************************
        //nazwa funkcji: zliczWystapienia
        //opis funkcji: zlicza wystąpienia liczb <1, 49> w zestawach losowań w tablicy dwuwymiarowej, a później wypisuje ilość wystąpień
        //parametry: zestaw - tablica dwuwymiarowa
        //zwracany typ i opis: brak
        //autor: Paweł
        //**************************
        private static void zliczWystapienia(int[,] zestaw)
        {
            int[] liczbaWystapien = new int[50];
            for (int i = 0; i < zestaw.GetLength(0); i++)
            {
                for (int j = 0; j < 6; j++)
                {
                    for (int k = 1; k < 50; k++)
                    {
                        if (k == zestaw[i, j]) liczbaWystapien[k]++;
                    }
                }
            }

            for (int i = 1; i < 50; i++)
            {
                Console.WriteLine($"Wystąpienia liczby {i}: {liczbaWystapien[i]}");
            }
        }
    }
}
