using System;
using System.Collections.Generic;
using System.Linq;

namespace GestioneLibri
{
    public class Mensola
    {
        private const int NUM_MAX_LIBRI = 50;
        private Libro[] libriArray;

        public Mensola()
        {
            libriArray = new Libro[NUM_MAX_LIBRI];
        }

        public int AggiungiLibro(Libro libro)
        {
            for (int i = 0; i < NUM_MAX_LIBRI; i++)
            {
                if (libriArray[i] == null)
                {
                    libriArray[i] = libro;
                    return i;
                }
            }
            return -1;
        }

        public List<Libro> GetTuttiLibri()
        {
            return libriArray.Where(l => l != null).ToList();
        }

        public int SetLibro(Libro libro, int posizione)
        {
            if (posizione < 0 || posizione >= NUM_MAX_LIBRI) return -1;
            libriArray[posizione] = libro;
            return 1;
        }

        public Libro GetLibro(int posizione)
        {
            if (posizione < 0 || posizione >= NUM_MAX_LIBRI) return null;
            return libriArray[posizione];
        }

        public int PosizionePerCodice(string codice)
        {
            for (int i = 0; i < NUM_MAX_LIBRI; i++)
                if (libriArray[i] != null && string.Equals(libriArray[i].CodLibro, codice, StringComparison.OrdinalIgnoreCase))
                    return i;
            return -1;
        }

        public bool CercaPerCodice(string codice, out Libro libroTrovato)
        {
            int pos = PosizionePerCodice(codice);
            if (pos >= 0)
            {
                libroTrovato = libriArray[pos];
                return true;
            }
            libroTrovato = null;
            return false;
        }

        public void EliminaLibro(string codice)
        {
            int pos = PosizionePerCodice(codice);
            if (pos == -1)
            {
                Console.WriteLine("Libro non trovato.");
                return;
            }
            libriArray[pos] = null;
            Console.WriteLine("Libro eliminato con successo.");
        }

        // Ricerca unificata: titolo, autore, genere, codice, ISBN, prezzo
        public List<Libro> RicercaUnificata(string testo, double? prezzoMin = null, double? prezzoMax = null)
        {
            var risultati = new List<Libro>();

            foreach (var l in libriArray)
            {
                if (l == null) continue;

                bool corrispondeTesto =
                    string.IsNullOrWhiteSpace(testo) ||
                    (l.Titolo?.IndexOf(testo, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (l.Autore?.IndexOf(testo, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (l.Genere?.IndexOf(testo, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (l.CodLibro?.IndexOf(testo, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (l.Isbn?.IndexOf(testo, StringComparison.OrdinalIgnoreCase) >= 0);

                bool corrispondePrezzo =
                    (!prezzoMin.HasValue || l.Prezzo() >= prezzoMin.Value) &&
                    (!prezzoMax.HasValue || l.Prezzo() <= prezzoMax.Value);

                if (corrispondeTesto && corrispondePrezzo)
                    risultati.Add(l);
            }

            return risultati;
        }
    }
}
