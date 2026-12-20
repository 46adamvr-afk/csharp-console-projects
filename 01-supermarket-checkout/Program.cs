using System;

namespace SupermarketCheckout
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Input
            Console.Write("Nome del cliente: ");
            string cliente = Console.ReadLine();

            Console.Write("Nome del primo prodotto: ");
            string nome1 = Console.ReadLine();
            Console.Write("Quantità: ");
            int qta1 = int.Parse(Console.ReadLine());
            Console.Write("Prezzo unitario (€): ");
            double prezzo1 = double.Parse(Console.ReadLine());

            Console.Write("Nome del secondo prodotto: ");
            string nome2 = Console.ReadLine();
            Console.Write("Quantità: ");
            int qta2 = int.Parse(Console.ReadLine());
            Console.Write("Prezzo unitario (€): ");
            double prezzo2 = double.Parse(Console.ReadLine());

            Console.Write("Nome del terzo prodotto: ");
            string nome3 = Console.ReadLine();
            Console.Write("Quantità: ");
            int qta3 = int.Parse(Console.ReadLine());
            Console.Write("Prezzo unitario (€): ");
            double prezzo3 = double.Parse(Console.ReadLine());

            Console.Write("Percentuale di sconto: ");
            double scontoPerc = double.Parse(Console.ReadLine());

            // Elaborazione
            double totale1 = qta1 * prezzo1;
            double totale2 = qta2 * prezzo2;
            double totale3 = qta3 * prezzo3;

            double totaleLordo = totale1 + totale2 + totale3;
            double valoreSconto = totaleLordo * (scontoPerc / 100.0);
            double totaleNetto = totaleLordo - valoreSconto;

            // Output: scontrino
            Console.WriteLine();
            Console.WriteLine(new string('=', 40));
            Console.WriteLine("              SCONTRINO");
            Console.WriteLine(new string('=', 40));
            Console.WriteLine($"Cliente: {cliente}");
            Console.WriteLine(new string('-', 40));
            Console.WriteLine($"{nome1}: {qta1} x {prezzo1:F2} = {totale1:F2} €");
            Console.WriteLine($"{nome2}: {qta2} x {prezzo2:F2} = {totale2:F2} €");
            Console.WriteLine($"{nome3}: {qta3} x {prezzo3:F2} = {totale3:F2} €");
            Console.WriteLine(new string('-', 40));
            Console.WriteLine($"Totale lordo:        {totaleLordo:F2} €");
            Console.WriteLine($"Sconto ({scontoPerc}%):      -{valoreSconto:F2} €");
            Console.WriteLine($"Totale da pagare:    {totaleNetto:F2} €");
            Console.WriteLine(new string('=', 40));
        }
    }
}
