using System;

namespace biblioteka2  
{
    public class Book
    {
        public string Naslov;
        public string Autor;
        public int Godina;
        public string Zanr;
        public int Stranice;
        public bool Dostupna;

        public static Book FromString(string linija)
        {
            string[] dijelovi = linija.Split('|');

            Book b = new Book();
            b.Naslov = dijelovi[0];
            b.Autor = dijelovi[1];
            b.Godina = int.Parse(dijelovi[2]);
            b.Zanr = dijelovi[3];
            b.Stranice = int.Parse(dijelovi[4]);
            b.Dostupna = dijelovi[5] == "Da";

            return b;
        }

        public override string ToString()
        {
            string dostupnaTekst;

            if (Dostupna)
                dostupnaTekst = "Da";
            else
                dostupnaTekst = "Ne";

            return Naslov + " | " + Autor + " | " + Godina + " | " +
                   Zanr + " | " + Stranice + " str | " + dostupnaTekst;
        }

 
        public string ToFileString()
        {
            string dostupnaTekst;

            if (Dostupna)
                dostupnaTekst = "Da";
            else
                dostupnaTekst = "Ne";

            return Naslov + "|" + Autor + "|" + Godina + "|" +
                   Zanr + "|" + Stranice + "|" + dostupnaTekst;
        }
    }
}

