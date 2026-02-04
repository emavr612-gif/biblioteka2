using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace biblioteka2
{
    public static class Admin
    {
        static string fileName = "books.txt";

       
        public static void SaveBook(string zapis)
        {
            StreamWriter sw = new StreamWriter(fileName, true);
            sw.WriteLine(zapis);
            sw.Close();
        }

 
        public static List<Book> LoadBooks()
        {
            List<Book> lista = new List<Book>();

            if (File.Exists(fileName) == false)
            {
                return lista;
            }

            StreamReader sr = new StreamReader(fileName);
            string linija;

            while ((linija = sr.ReadLine()) != null)
            {
                Book b = Book.FromString(linija);
                lista.Add(b);
            }

            sr.Close();
            return lista;
        }

     
        public static List<string> GetAllAsStrings()
        {
            List<string> rezultat = new List<string>();
            List<Book> knjige = LoadBooks();

            foreach (Book b in knjige)
            {
                rezultat.Add(b.ToString());
            }

            return rezultat;
        }

       
        public static List<string> SearchByTitleOrAuthor(string query)
        {
            List<string> rezultat = new List<string>();
            List<Book> knjige = LoadBooks();

            foreach (Book b in knjige)
            {
                if (b.Naslov.ToLower().Contains(query.ToLower()) ||
                    b.Autor.ToLower().Contains(query.ToLower()))
                {
                    rezultat.Add(b.ToString());
                }
            }

            return rezultat;
        }

 
        public static List<string> GetCountByGenre()
        {
            List<string> rezultat = new List<string>();
            List<Book> knjige = LoadBooks();

            Dictionary<string, int> brojac = new Dictionary<string, int>();

            foreach (Book b in knjige)
            {
                if (brojac.ContainsKey(b.Zanr))
                {
                    brojac[b.Zanr]++;
                }
                else
                {
                    brojac.Add(b.Zanr, 1);
                }
            }

            foreach (string zanr in brojac.Keys)
            {
                rezultat.Add(zanr + ": " + brojac[zanr]);
            }

            return rezultat;
        }
    }
}

