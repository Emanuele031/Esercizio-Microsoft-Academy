using System;
using System.Collections.Generic;

namespace GestioneLibri
{
    public class GestioneIO
    {
        public int Menu()
        {
            Console.WriteLine("=== Gestione Libreria ===");
            Console.WriteLine("1. Inserire un libro");
            Console.WriteLine("2. Visualizzare tutti i libri");
            Console.WriteLine("3. Ricerca avanzata");
            Console.WriteLine("4. Modificare un libro");
            Console.WriteLine("5. Eliminare un libro");
            Console.WriteLine("0. Uscire");
            Console.Write("Scelta: ");

            int scelta;
            while (!int.TryParse(Console.ReadLine(), out scelta))
                Console.Write("Inserisci un numero valido: ");

            return scelta;
        }

        public void InserisciLibro(Mensola mensola)
        {
            Libro libro = new Libro();

            Console.Write("Codice libro: ");
            string codice = (Console.ReadLine() ?? "").Trim();
            if (string.IsNullOrWhiteSpace(codice))
            {
                Console.WriteLine("Codice non valido.");
                return;
            }

            if (mensola.CercaPerCodice(codice, out _))
            {
                Console.WriteLine("Errore: codice libro già esistente!");
                return;
            }
            libro.CodLibro = codice;

            Console.Write("Titolo: ");
            libro.Titolo = Console.ReadLine();

            Console.Write("Autore: ");
            libro.Autore = Console.ReadLine();

            int numPagine;
            do
            {
                Console.Write("Numero pagine: ");
            } while (!int.TryParse(Console.ReadLine(), out numPagine) || numPagine <= 0);
            libro.NumPagine = numPagine;

            string isbn;
            do
            {
                Console.Write("ISBN (10 o 13, trattini permessi): ");
                isbn = (Console.ReadLine() ?? "").Replace(" ", "");
            } while (!ValidaISBN(isbn));
            libro.Isbn = isbn;

            Console.Write("Genere: ");
            libro.Genere = Console.ReadLine();

            int index = mensola.AggiungiLibro(libro);
            if (index >= 0)
                Console.WriteLine($"Libro aggiunto con successo alla posizione {index}!");
            else
                Console.WriteLine("Mensola piena. Impossibile aggiungere il libro.");
        }

        public void MostraTuttiLibri(List<Libro> libri)
        {
            if (libri == null || libri.Count == 0)
            {
                Console.WriteLine("Nessun libro presente.");
                return;
            }

            Console.WriteLine("=== Elenco libri ===");
            foreach (var libro in libri)
                Console.WriteLine(libro);
        }

        public void RicercaUnificata(Mensola mensola)
        {
            Console.WriteLine("\n=== Ricerca Unificata ===");
            Console.WriteLine("Inserisci i criteri desiderati. Lascia vuoti quelli che vuoi ignorare.");

            Console.Write("Testo (titolo, autore, genere, codice, ISBN): ");
            string testo = Console.ReadLine();

            Console.Write("Prezzo minimo: ");
            bool minValido = double.TryParse(Console.ReadLine(), out double min);

            Console.Write("Prezzo massimo: ");
            bool maxValido = double.TryParse(Console.ReadLine(), out double max);

            double? prezzoMin = minValido ? min : (double?)null;
            double? prezzoMax = maxValido ? max : (double?)null;

            var risultati = mensola.RicercaUnificata(testo, prezzoMin, prezzoMax);

            if (risultati.Count == 0)
                Console.WriteLine("Nessun libro trovato.");
            else
            {
                Console.WriteLine($"\nRisultati trovati: {risultati.Count}");
                foreach (var l in risultati)
                    Console.WriteLine(l);
            }
        }

        public void ModificaLibro(Mensola mensola)
        {
            Console.Write("Inserisci il CODICE del libro da modificare: ");
            string codice = Console.ReadLine();

            int pos = mensola.PosizionePerCodice(codice);
            if (pos == -1)
            {
                Console.WriteLine("Libro non trovato.");
                return;
            }

            var libro = mensola.GetLibro(pos);
            if (libro == null)
            {
                Console.WriteLine("Libro non trovato.");
                return;
            }

            Console.WriteLine("\n--- Modifica Libro ---");
            Console.WriteLine("Premi INVIO per lasciare invariato un campo.\n");

            Console.Write($"Titolo ({libro.Titolo}): ");
            string nuovoTitolo = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(nuovoTitolo))
                libro.Titolo = nuovoTitolo;

            Console.Write($"Autore ({libro.Autore}): ");
            string nuovoAutore = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(nuovoAutore))
                libro.Autore = nuovoAutore;

            Console.Write($"Numero pagine ({libro.NumPagine}): ");
            string pagineInput = Console.ReadLine();
            if (int.TryParse(pagineInput, out int nuovePagine) && nuovePagine > 0)
                libro.NumPagine = nuovePagine;

            Console.Write($"Genere ({libro.Genere}): ");
            string nuovoGenere = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(nuovoGenere))
                libro.Genere = nuovoGenere;

            Console.Write($"ISBN ({libro.Isbn}): ");
            string nuovoIsbn = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(nuovoIsbn))
            {
                nuovoIsbn = nuovoIsbn.Replace(" ", "");
                if (ValidaISBN(nuovoIsbn))
                    libro.Isbn = nuovoIsbn;
                else
                    Console.WriteLine("ISBN non valido, valore ignorato.");
            }

            mensola.SetLibro(libro, pos);
            Console.WriteLine("\n Modifica completata!");
        }

        public void EliminaLibro(Mensola mensola)
        {
            Console.Write("Inserisci il codice del libro da eliminare: ");
            string codice = Console.ReadLine();
            mensola.EliminaLibro(codice);
        }

        private bool ValidaISBN(string isbn)
        {
            if (string.IsNullOrWhiteSpace(isbn)) return false;
            string solo = isbn.Replace("-", "");
            if (solo.Length != 10 && solo.Length != 13) return false;

            for (int i = 0; i < solo.Length; i++)
                if (!char.IsDigit(solo[i]) && !(i == 9 && solo[i] == 'X' && solo.Length == 10))
                    return false;

            return true;
        }
    }
}
