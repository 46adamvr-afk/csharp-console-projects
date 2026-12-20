using System;

namespace GradeStatistics
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int validi = 0, sufficienti = 0, insufficienti = 0;
            double somma = 0;

            Console.Write("Inserisci un voto (0 per terminare): ");
            double voto = Convert.ToDouble(Console.ReadLine());

            while (voto != 0)
            {
                if (voto < 1 || voto > 10)
                {
                    Console.WriteLine("Errore: voto non valido (deve essere tra 1 e 10)");
                }
                else
                {
                    validi++;
                    somma += voto;

                    if (voto >= 6)
                    {
                        sufficienti++;
                        if (voto >= 8)
                        {
                            Console.WriteLine("Ottimo risultato!");
                        }
                    }
                    else
                    {
                        insufficienti++;
                    }
                }

                Console.Write("Inserisci un voto (0 per terminare): ");
                voto = Convert.ToDouble(Console.ReadLine());
            }

            Console.WriteLine("Voti validi: " + validi);
            Console.WriteLine("Sufficienti: " + sufficienti);
            Console.WriteLine("Insufficienti: " + insufficienti);
            if (validi > 0)
            {
                Console.WriteLine("Media dei voti validi: " + (somma / validi).ToString("F2"));
            }

            Console.ReadKey();
        }
    }
}
