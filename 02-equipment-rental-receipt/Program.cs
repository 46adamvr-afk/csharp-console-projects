using System;

namespace EquipmentRentalReceipt
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Azienda
            Console.Write("Nome impresa: ");
            string na = Console.ReadLine();

            // Strumenti
            Console.ForegroundColor = ConsoleColor.DarkMagenta;

            Console.Write("Nome del primo strumento noleggiato: ");
            string sn1 = Console.ReadLine();
            Console.Write("Giorni di noleggio: ");
            int gn1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Tariffa giornaliera: ");
            double tn1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("\nNome del secondo strumento noleggiato: ");
            string sn2 = Console.ReadLine();
            Console.Write("Giorni di noleggio: ");
            int gn2 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Tariffa giornaliera: ");
            double tn2 = Convert.ToDouble(Console.ReadLine());

            Console.Write("\nNome del terzo strumento noleggiato: ");
            string sn3 = Console.ReadLine();
            Console.Write("Giorni di noleggio: ");
            int gn3 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Tariffa giornaliera: ");
            double tn3 = Convert.ToDouble(Console.ReadLine());

            // Quota assicurativa
            Console.Write("\nInserire percentuale per la quota assicurativa: ");
            double perc = Convert.ToDouble(Console.ReadLine());

            // Calcoli
            double tot1 = gn1 * tn1;
            double tot2 = gn2 * tn2;
            double tot3 = gn3 * tn3;
            double totale = tot1 + tot2 + tot3;
            double totas = totale * (perc / 100.0);
            double totalefinale = totale + totas;

            // Output: scontrino
            Console.WriteLine();
            Console.WriteLine(new string('=', 40));
            Console.WriteLine("              SCONTRINO");
            Console.WriteLine(new string('=', 40));
            Console.WriteLine($"Cliente: {na}");
            Console.WriteLine(new string('-', 40));
            Console.WriteLine($"{sn1}: {gn1} x {tn1:F2} = {tot1:F2} euro");
            Console.WriteLine($"{sn2}: {gn2} x {tn2:F2} = {tot2:F2} euro");
            Console.WriteLine($"{sn3}: {gn3} x {tn3:F2} = {tot3:F2} euro");
            Console.WriteLine(new string('-', 40));
            Console.WriteLine($"Totale lordo:        {totale:F2} euro");
            Console.WriteLine($"Quota assicurativa ({perc}%): {totas:F2} euro");
            Console.WriteLine($"Totale da pagare:    {totalefinale:F2} euro");
            Console.WriteLine(new string('=', 40));

            Console.ResetColor();
        }
    }
}
