using System;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        Console.Write("Ile liczb? ");
        int ile = int.Parse(Console.ReadLine());
        int[] tab = new int[ile];

        // 1. Zwykła pętla (odpowiednik indeksowania)
        Stopwatch sw = Stopwatch.StartNew();
        for (int i = 0; i < ile; i++)
        {
            tab[i] = i;
        }
        sw.Stop();
        Console.WriteLine($"Czas: {sw.Elapsed.TotalSeconds} s");
    }
}
