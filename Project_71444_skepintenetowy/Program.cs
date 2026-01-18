using System;
using System.Collections.Generic;

class Produkt
{
    public int Id { get; set; }
    public string Nazwa { get; set; }
    public string Kategoria { get; set; } // Odzież 
    public double Cena { get; set; }

    public void Wyswietl()
    {
        Console.WriteLine(
            "ID: " + Id +
            ", Nazwa: " + Nazwa +
            ", Kategoria: " + Kategoria +
            ", Cena: " + Cena + " zł"
        );
    }
}

class Sklep
{
    private List<Produkt> produkty = new List<Produkt>();
    private int nextId = 1;

  
    public void DodajProdukt(string nazwa, string kategoria, double cena)
    {
        Produkt p = new Produkt();
        p.Id = nextId;
        p.Nazwa = nazwa;
        p.Kategoria = kategoria;
        p.Cena = cena;

        produkty.Add(p);
        nextId++;

        Console.WriteLine("Produkt dodany.");
    }

    // READ
    public void WyswietlProdukty()
    {
        if (produkty.Count == 0)
        {
            Console.WriteLine("Brak produktów w sklepie.");
        }

        foreach (Produkt p in produkty)
        {
            p.Wyswietl();
        }
    }

    // obnowa
    public void EdytujProdukt(int id, string nowaNazwa, double nowaCena)
    {
        foreach (Produkt p in produkty)
        {
            if (p.Id == id)
            {
                p.Nazwa = nowaNazwa;
                p.Cena = nowaCena;
                Console.WriteLine("Produkt zaktualizowany.");
            }
        }
    }

    // delete
    public void UsunProdukt(int id)
    {
        for (int i = 0; i < produkty.Count; i++)
        {
            if (produkty[i].Id == id)
            {
                produkty.RemoveAt(i);
                Console.WriteLine("Produkt usunięty.");
            }
        }
    }
}

class Program
{
    static void Main()
    {
        Sklep sklep = new Sklep();
        bool dziala = true;

        while (dziala)
        {
            Console.WriteLine("\n--- SKLEP INTERNETOWY ---");
            Console.WriteLine("1. Dodaj produkt");
            Console.WriteLine("2. Wyświetl produkty");
            Console.WriteLine("3. Edytuj produkt");
            Console.WriteLine("4. Usuń produkt");
            Console.WriteLine("5. Wyjście");
            Console.Write("Wybierz opcję: ");

            string wybor = Console.ReadLine();

            if (wybor == "1")
            {
                Console.Write("Nazwa produktu: ");
                string nazwa = Console.ReadLine();

                Console.Write("Kategoria (Odzież/Obuwie): ");
                string kategoria = Console.ReadLine();

                Console.Write("Cena: ");
                double cena = double.Parse(Console.ReadLine());

                sklep.DodajProdukt(nazwa, kategoria, cena);
            }
            else if (wybor == "2")
            {
                sklep.WyswietlProdukty();
            }
            else if (wybor == "3")
            {
                Console.Write("ID produktu do edycji: ");
                int id = int.Parse(Console.ReadLine());

                Console.Write("Nowa nazwa: ");
                string nazwa = Console.ReadLine();

                Console.Write("Nowa cena: ");
                double cena = double.Parse(Console.ReadLine());

                sklep.EdytujProdukt(id, nazwa, cena);
            }
            else if (wybor == "4")
            {
                Console.Write("ID produktu do usunięcia: ");
                int id = int.Parse(Console.ReadLine());

                sklep.UsunProdukt(id);
            }
            else if (wybor == "5")
            {
                dziala = false;
            }
        }
    }
}
