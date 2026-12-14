using System;

class Pajzs
{
    public string Nev;
    public int Kapacitas;
    public int Toltes;

    public Pajzs(string nev, int kapacitas, int toltes)
    {
        Nev = nev;
        Kapacitas = kapacitas;
        Toltes = toltes;
    }
}

class Program
{
    static int Mintak(Pajzs[] tomb)
    {
        tomb[0] = new Pajzs("Bjorn's wrath", 120, 10);
        tomb[1] = new Pajzs("Odyn's ravens nest", 230, 20);
        tomb[2] = new Pajzs("Baldur's immortality", 300, 30);
        return 3;
    }

    static void Nevek(Pajzs[] tomb, int db)
    {
        for (int i = 0; i < db; i++)
        {
            Console.WriteLine(tomb[i].Nev);
        }
    }

    static int Keres(Pajzs[] tomb, int db, string nev)
    {
        for (int i = 0; i < db; i++)
        {
            if (tomb[i].Nev.Trim().ToLower() == nev.Trim().ToLower())
            {
                return i;
            }
        }
        return -1;
    }

    static int SzamotKer(string kerdes, int min, int max)
    {
        while (true)
        {
            Console.WriteLine(kerdes);
            if (int.TryParse(Console.ReadLine(), out int szam) && szam >= min && szam <= max)
            {
                return szam;
            }
        }
    }

    static int Felvesz(Pajzs[] tomb, int db)
    {
        if (db == tomb.Length)
        {
            Console.WriteLine("Megtelt a lista.");
            return db;
        }

        string nev = "";
        while (nev == "" || Keres(tomb, db, nev) != -1)
        {
            Console.WriteLine("Az új pajzs neve:");
            nev = (Console.ReadLine() ?? "").Trim();
        }

        int kapacitas = SzamotKer("Kapacitás (1–10000):", 1, 10000);
        int toltes = SzamotKer("Töltés (1–10000):", 1, 10000);

        tomb[db] = new Pajzs(nev, kapacitas, toltes);
        return db + 1;
    }

    static int MaradoPajzs(Pajzs valasztott, int kor)
    {
        int pont = valasztott.Kapacitas;

        for (int i = 0; i < kor; i++)
        {
            pont = Math.Max(pont - 30, 0);
            if (pont == 0)
            {
                break;
            }
            pont = Math.Min(pont + valasztott.Toltes, valasztott.Kapacitas);
        }
        return pont;
    }

    static void Main()
    {
        Pajzs[] tomb = new Pajzs[10];
        int db = Mintak(tomb);
        Random veletlen = new Random();

        while (true)
        {
            int menu = SzamotKer("1 – Én választok   2 – Sorsolj   3 – Új elem   0 – Kilépés", 0, 3);

            if (menu == 0)
            {
                break;
            }

            if (menu == 3)
            {
                db = Felvesz(tomb, db);
                continue;
            }

            int hely = -1;

            if (menu == 1)
            {
                Nevek(tomb, db);
                while (hely == -1)
                {
                    Console.WriteLine("Melyiket választod? Írd be a nevét!");
                    hely = Keres(tomb, db, Console.ReadLine() ?? "");
                    if (hely == -1)
                    {
                        Console.WriteLine("Hiba: nincs ilyen pajzs!");
                    }
                }
            }
            else
            {
                hely = veletlen.Next(db);
                Console.WriteLine("A gép választása: " + tomb[hely].Nev);
            }

            int kor = SzamotKer("Hány körig vizsgáljuk a pajzsot? (1–20)", 1, 20);
            Console.WriteLine("A pajzsban " + MaradoPajzs(tomb[hely], kor) + " pont maradt.");
        }
    }
}