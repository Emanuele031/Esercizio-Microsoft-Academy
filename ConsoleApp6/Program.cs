using System;

namespace GestioneLibri
{
    class Program
    {
        static void Main(string[] args)
        {
            GestioneIO gestioneIO = new GestioneIO();
            Mensola mensola = new Mensola();
            int scelta;

            do
            {
                scelta = gestioneIO.Menu();

                switch (scelta)
                {
                    case 1:
                        gestioneIO.InserisciLibro(mensola);
                        break;
                    case 2:
                        gestioneIO.MostraTuttiLibri(mensola.GetTuttiLibri());
                        break;
                    case 3:
                        gestioneIO.RicercaUnificata(mensola);
                        break;
                    case 4:
                        gestioneIO.ModificaLibro(mensola);
                        break;
                    case 5:
                        gestioneIO.EliminaLibro(mensola);
                        break;
                    case 0:
                        Console.WriteLine("Uscita in corso...");
                        break;
                    default:
                        Console.WriteLine("Scelta non valida. Riprova.");
                        break;
                }

                if (scelta != 0)
                {
                    Console.WriteLine("\nPremi un tasto per continuare...");
                    Console.ReadKey();
                    Console.Clear();
                }

            } while (scelta != 0);
        }
    }
}



