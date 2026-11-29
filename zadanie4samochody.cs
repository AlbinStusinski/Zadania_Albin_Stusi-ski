using System;
class Segment
{
    public string Nazwa;
    public double CenaZaDobe;

    public Segment(string nazwa, double cena)
    {
        Nazwa = nazwa;
        CenaZaDobe = cena;
    }
}

class Pojazd
{
    public string Marka;
    public string Model;
    public Segment Segment;

    public Pojazd(string marka, string model, Segment segment)
    {
        Marka = marka;
        Model = model;
        Segment = segment;
    }
}

class Klient
{
    public int Id;
    public string Imie;
    public string Nazwisko;
    public string Telefon;

    public Klient(int id, string imie, string nazwisko, string telefon)
    {
        Id = id;
        Imie = imie;
        Nazwisko = nazwisko;
        Telefon = telefon;
    }
}

class OsobaOdbierajaca
{
    public int Id;
    public string Imie;
    public string Nazwisko;
    public string Telefon;

    public OsobaOdbierajaca(int id, string imie, string nazwisko, string telefon)
    {
        Id = id;
        Imie = imie;
        Nazwisko = nazwisko;
        Telefon = telefon;
    }
}

class Odbior
{
    public string MiejscePodstawienia;
    public string Godzina;

    public Odbior(string miejsce, string godzina)
    {
        MiejscePodstawienia = miejsce;
        Godzina = godzina;
    }
}

class OkresNajmu
{
    public DateTime DataRozpoczecia;
    public DateTime DataZakonczenia;

    public OkresNajmu(DateTime poczatek, DateTime koniec)
    {
        DataRozpoczecia = poczatek;
        DataZakonczenia = koniec;
    }

    public int ObliczLiczbeDni()
    {
        return (DataZakonczenia - DataRozpoczecia).Days;
    }
}

class UmowaNajmu
{
    public int NumerUmowy;
    public Pojazd Pojazd;
    public Klient Klient;
    public OsobaOdbierajaca OsobaOdbierajaca;
    public Odbior Odbior;
    public OkresNajmu OkresNajmu;

    public UmowaNajmu(int numer, Pojazd pojazd, Klient klient,
        OsobaOdbierajaca osoba, Odbior odbior, OkresNajmu okres)
    {
        NumerUmowy = numer;
        Pojazd = pojazd;
        Klient = klient;
        OsobaOdbierajaca = osoba;
        Odbior = odbior;
        OkresNajmu = okres;
    }

    public double ObliczCene()
    {
        return Pojazd.Segment.CenaZaDobe * OkresNajmu.ObliczLiczbeDni();
    }

    public void WyswietlUmowe()
    {
        Console.WriteLine("===== UMOWA NAJMU SAMOCHODU =====");

        Console.WriteLine("Numer umowy: " + NumerUmowy);

        Console.WriteLine("\nPOJAZD:");
        Console.WriteLine("Marka: " + Pojazd.Marka);
        Console.WriteLine("Model: " + Pojazd.Model);
        Console.WriteLine("Segment: " + Pojazd.Segment.Nazwa);
        Console.WriteLine("Cena za dobe: " + Pojazd.Segment.CenaZaDobe + " zl");

        Console.WriteLine("\nKLIENT:");
        Console.WriteLine("Imie i nazwisko: " + Klient.Imie + " " + Klient.Nazwisko);
        Console.WriteLine("Telefon: " + Klient.Telefon);

        Console.WriteLine("\nOSOBA ODBIERAJACA:");
        Console.WriteLine("ID: " + OsobaOdbierajaca.Id);
        Console.WriteLine("Imie i nazwisko: " + OsobaOdbierajaca.Imie + " " + OsobaOdbierajaca.Nazwisko);
        Console.WriteLine("Telefon: " + OsobaOdbierajaca.Telefon);

        Console.WriteLine("\nODBIOR:");
        Console.WriteLine("Miejsce: " + Odbior.MiejscePodstawienia);
        Console.WriteLine("Godzina: " + Odbior.Godzina);

        Console.WriteLine("\nOKRES NAJMU:");
        Console.WriteLine("Od: " + OkresNajmu.DataRozpoczecia.ToShortDateString());
        Console.WriteLine("Do: " + OkresNajmu.DataZakonczenia.ToShortDateString());
        Console.WriteLine("Liczba dni: " + OkresNajmu.ObliczLiczbeDni());

        Console.WriteLine("\nKOSZT WYNAJMU:");
        Console.WriteLine("Cena calkowita: " + ObliczCene() + " zl");
    }
}
//main
class Program
{
    static void Main(string[] args)
    {
        Segment segment = new Segment("Kompakt", 150);

        Pojazd pojazd = new Pojazd("Toyota", "Corolla", segment);

        Klient klient = new Klient(1, "Jan", "Kowalski", "123456789");

        OsobaOdbierajaca osoba = new OsobaOdbierajaca(
            2, "Adam", "Nowak", "987654321");

        Odbior odbior = new Odbior("Katowice, ul. Warszawska 10", "10:00");
		
        OkresNajmu okres = new OkresNajmu(
            new DateTime(2026, 11, 23),
            new DateTime(2026, 11, 30));

        // umowa
        UmowaNajmu umowa = new UmowaNajmu(
            1001, pojazd, klient, osoba, odbior, okres);

        umowa.WyswietlUmowe();

        Console.ReadKey();
    }
}