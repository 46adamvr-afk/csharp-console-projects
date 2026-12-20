using System;

namespace BusAccessControl
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Variabili di input (valori di esempio, modificabili a piacimento)
            bool in_orario = true;
            bool ha_biglietto = true;
            bool is_dipendente = false;
            bool ha_bagaglio_pesante = true;
            bool ha_permesso = false;
            bool c_e_sciopero = false;

            Console.WriteLine("=== CONTROLLO ACCESSI PULLMAN DI LINEA ===");
            Console.WriteLine("In orario ..............: " + in_orario);
            Console.WriteLine("Biglietto valido .......: " + ha_biglietto);
            Console.WriteLine("Dipendente azienda .....: " + is_dipendente);
            Console.WriteLine("Bagaglio pesante .......: " + ha_bagaglio_pesante);
            Console.WriteLine("Permesso temporaneo ....: " + ha_permesso);
            Console.WriteLine("Sciopero in corso ......: " + c_e_sciopero);
            Console.WriteLine();

            // BLOCCO 1 - Imbarco rapido (AND)
            if (in_orario && ha_biglietto)
            {
                Console.WriteLine("Imbarco immediato autorizzato.");
            }
            else
            {
                Console.WriteLine("Imbarco immediato non consentito: controlla orario o biglietto.");
            }

            // BLOCCO 2 - Corsia preferenziale (OR e NOT)
            if ((is_dipendente || !ha_bagaglio_pesante) && ha_biglietto)
            {
                Console.WriteLine("Accesso consentito dalla corsia prioritaria.");
            }
            else
            {
                Console.WriteLine("Accesso dalla corsia standard.");
            }

            // BLOCCO 3 - Controllo finale del viaggio (combinato)
            if (in_orario && (ha_biglietto || ha_permesso) && !c_e_sciopero)
            {
                Console.WriteLine("Via libera: buon viaggio!");
            }
            else
            {
                Console.WriteLine("Impossibile viaggiare oggi.");
            }

            Console.WriteLine();
            Console.WriteLine("Premere un tasto per uscire...");
            Console.ReadKey();
        }
    }
}
