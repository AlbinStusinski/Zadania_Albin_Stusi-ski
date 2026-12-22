using System;
using System.Collections.Generic;
using System.Linq;
namespace BibliotekaApp;
public abstract class PozycjaBiblioteczna
{
    public string Id { get; }
    public string Tytul { get; }
    public string Autor { get; }
    public bool CzyDostepna { get; private set; } = true;
    protected PozycjaBiblioteczna(string id, string tytul, string autor)
    {
        if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(tytul))
            throw new ArgumentException("Brak wymaganych danych pozycji.");
        Id = id;
        Tytul = tytul;
        Autor = autor;
    }
    public abstract int DniWypozyczenia();
    public abstract string Opis();
    public void Wypozycz()
    {
        if (!CzyDostepna) throw new InvalidOperationException("Pozycja jest już wypożyczona.");
        CzyDostepna = false;
    }
    public void Zwroc() => CzyDostepna = true;
}
public sealed class Ksiazka : PozycjaBiblioteczna
{
    public string Isbn { get; }
    public Ksiazka(string id, string tytul, string autor, string isbn)
        : base(id, tytul, autor) => Isbn = isbn;
    public override int DniWypozyczenia() => 14;
    public override string Opis() => $"[Książka] {Id}: {Tytul} - {Autor} (ISBN: {Isbn})";
}
public sealed class Czasopismo : PozycjaBiblioteczna
{
    public int NumerWydania { get; }
    public Czasopismo(string id, string tytul, string autor, int numerWydania)
        : base(id, tytul, autor) => NumerWydania = numerWydania;
    public override int DniWypozyczenia() => 7;
    public override string Opis() => $"[Czasopismo] {Id}: {Tytul} (nr {NumerWydania})";
}
public sealed class Audiobook : PozycjaBiblioteczna
{
    public int Minuty { get; }
    public Audiobook(string id, string tytul, string autor, int minuty)
        : base(id, tytul, autor) => Minuty = minuty;

    public override int DniWypozyczenia() => 21;
    public override string Opis() => $"[Audiobook] {Id}: {Tytul} - {Autor} ({Minuty} min)";
}
public sealed class Czytelnik
{
    public string NumerKarty { get; }
    public string ImieINazwisko { get; }
    public Czytelnik(string numerKarty, string imieINazwisko)
    {
        NumerKarty = numerKarty;
        ImieINazwisko = imieINazwisko;
    }
}
public sealed class Wypozyczenie
{
    public string Id { get; }
    public PozycjaBiblioteczna Pozycja { get; }
    public Czytelnik Czytelnik { get; }
    public DateTime TerminZwrotu { get; }
    public bool CzyZakonczone { get; private set; }
    public Wypozyczenie(string id, PozycjaBiblioteczna pozycja, Czytelnik czytelnik, DateTime data)
    {
        Id = id;
        Pozycja = pozycja;
        Czytelnik = czytelnik;
        TerminZwrotu = data.AddDays(pozycja.DniWypozyczenia());
    }
    public void Zakoncz()
    {
        CzyZakonczone = true;
        Pozycja.Zwroc();
    }
}
public sealed class Biblioteka
{
    private readonly List<PozycjaBiblioteczna> _pozycje = new();
    private readonly Dictionary<string, Czytelnik> _czytelnicy = new();
    private readonly List<Wypozyczenie> _wypozyczenia = new();
    private int _licznik = 1;

    public void DodajPozycje(PozycjaBiblioteczna pozycja) => _pozycje.Add(pozycja);
    public void ZarejestrujCzytelnika(Czytelnik czytelnik) => _czytelnicy[czytelnik.NumerKarty] = czytelnik;
    public Wypozyczenie Wypozycz(string idPozycji, string numerKarty, DateTime data)
    {
        var pozycja = _pozycje.First(p => p.Id == idPozycji);
        var czytelnik = _czytelnicy[numerKarty];
        pozycja.Wypozycz();
        var wypozyczenie = new Wypozyczenie($"W-{_licznik++:000}", pozycja, czytelnik, data);
        _wypozyczenia.Add(wypozyczenie);
        return wypozyczenie;
    }
    public void Zwroc(string idWypozyczenia)
    {
        var wypozyczenie = _wypozyczenia.First(w => w.Id == idWypozyczenia);
        wypozyczenie.Zakoncz();
    }
    public IReadOnlyList<PozycjaBiblioteczna> Katalog() => _pozycje;
    public IEnumerable<Wypozyczenie> AktywneWypozyczenia() => _wypozyczenia.Where(w => !w.CzyZakonczone);
}
internal static class Program
{
    private static void Main()
    {
        var biblioteka = new Biblioteka();
        biblioteka.DodajPozycje(new Ksiazka("P-1", "Czysty kod", "R. Martin", "978-83-283-0234-1"));
        biblioteka.DodajPozycje(new Czasopismo("P-2", "Programista", "Redakcja", 112));
        biblioteka.DodajPozycje(new Audiobook("P-3", "Diuna", "F. Herbert", 1260));
        biblioteka.ZarejestrujCzytelnika(new Czytelnik("K-1", "Anna Kowalska"));
        foreach (var p in biblioteka.Katalog())
            Console.WriteLine(p.Opis());
        var w1 = biblioteka.Wypozycz("P-1", "K-1", new DateTime(2026, 12, 22));
        var w2 = biblioteka.Wypozycz("P-2", "K-1", new DateTime(2026, 12, 22));
        Console.WriteLine($"\nWypożyczono {w1.Id} do {w1.TerminZwrotu:yyyy-MM-dd}");
        biblioteka.Zwroc(w1.Id);
        Console.WriteLine($"Po zwrocie {w1.Id} dostępna: {w1.Pozycja.CzyDostepna}");
        foreach (var w in biblioteka.AktywneWypozyczenia())
            Console.WriteLine($"Aktywne: {w.Id} - {w.Pozycja.Tytul} ({w.Czytelnik.ImieINazwisko})");
    }
}
