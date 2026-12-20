using System;

namespace EventTicketing
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Età della persona: ");
            int eta = Convert.ToInt32(Console.ReadLine());

            Console.Write("Sei uno studente? (true/false): ");
            bool stu = Convert.ToBoolean(Console.ReadLine());

            Console.Write("Sei accompagnato/a da un adulto/a pagante? (true/false): ");
            bool acc = Convert.ToBoolean(Console.ReadLine());

            int prezzo;
            string motivo;

            if (eta < 18)
            {
                if (acc)
                {
                    prezzo = 0;
                    motivo = "Il minorenne è accompagnato";
                }
                else
                {
                    prezzo = 8;
                    motivo = "Il minorenne non è accompagnato";
                }
            }
            else
            {
                if (stu)
                {
                    prezzo = 10;
                    motivo = "Lo studente è maggiorenne";
                }
                else
                {
                    prezzo = 15;
                    motivo = "Biglietto base";

                    if (eta >= 65)
                    {
                        prezzo = 11;
                        motivo = "Biglietto scontato";
                    }
                }
            }

            Console.WriteLine("Prezzo: " + prezzo + " Euro");
            Console.WriteLine("Motivo: " + motivo);
        }
    }
}
