using System;

namespace GestioneLibri
{
    public class Libro
    {
        public string CodLibro { get; set; }
        public string Titolo { get; set; }
        public string Autore { get; set; }
        public int NumPagine { get; set; }
        public string Isbn { get; set; }
        public string Genere { get; set; }

        public double CostoPagina { get; set; } = 0.05;
        private const double costoFisso = 7.5;

        public Libro() { }

        public double Prezzo()
        {
            return costoFisso + NumPagine * CostoPagina;
        }

        public override string ToString()
        {
            return $"{CodLibro} - {Titolo} di {Autore} ({NumPagine} pagine) | Prezzo: {Prezzo():0.00} EUR | ISBN: {Isbn} | Genere: {Genere}";
        }

        public override bool Equals(object obj)
        {
            if (obj is Libro other)
                return string.Equals(this.CodLibro, other.CodLibro, StringComparison.OrdinalIgnoreCase);
            return false;
        }

        public override int GetHashCode()
        {
            return (CodLibro ?? "").ToLowerInvariant().GetHashCode();
        }
    }
}
