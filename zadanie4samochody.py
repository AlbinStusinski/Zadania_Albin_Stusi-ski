
from datetime import datetime

class Segment:
    def __init__(self, nazwa, cena):
        self.nazwa = nazwa
        self.cena_za_dobe = cena

class Pojazd:
    def __init__(self, marka, model, segment):
        self.marka = marka
        self.model = model
        self.segment = segment

class Klient:
    def __init__(self, id, imie, nazwisko, telefon):
        self.id = id
        self.imie = imie
        self.nazwisko = nazwisko
        self.telefon = telefon

class OsobaOdbierajaca:
    def __init__(self, id, imie, nazwisko, telefon):
        self.id = id
        self.imie = imie
        self.nazwisko = nazwisko
        self.telefon = telefon

class Odbior:
    def __init__(self, miejsce, godzina):
        self.miejsce_podstawienia = miejsce
        self.godzina = godzina

class OkresNajmu:
    def __init__(self, poczatek, koniec):
        self.data_rozpoczecia = poczatek
        self.data_zakonczenia = koniec

    def oblicz_liczbe_dni(self):
        return (self.data_zakonczenia - self.data_rozpoczecia).days

class UmowaNajmu:
    def __init__(self, numer, pojazd, klient, osoba, odbior, okres):
        self.numer_umowy = numer
        self.pojazd = pojazd
        self.klient = klient
        self.osoba_odbierajaca = osoba
        self.odbior = odbior
        self.okres_najmu = okres

    def oblicz_cene(self):
        return self.pojazd.segment.cena_za_dobe * self.okres_najmu.oblicz_liczbe_dni()

    def wyswietl_umowe(self):
        print("===== UMOWA NAJMU SAMOCHODU =====")

        print("Numer umowy:", self.numer_umowy)

        print("\nPOJAZD:")
        print("Marka:", self.pojazd.marka)
        print("Model:", self.pojazd.model)
        print("Segment:", self.pojazd.segment.nazwa)
        print("Cena za dobe:", self.pojazd.segment.cena_za_dobe, "zl")

        print("\nKLIENT:")
        print("Imie i nazwisko:", self.klient.imie, self.klient.nazwisko)
        print("Telefon:", self.klient.telefon)

        print("\nOSOBA ODBIERAJACA:")
        print("ID:", self.osoba_odbierajaca.id)
        print("Imie i nazwisko:", self.osoba_odbierajaca.imie, self.osoba_odbierajaca.nazwisko)
        print("Telefon:", self.osoba_odbierajaca.telefon)

        print("\nODBIOR:")
        print("Miejsce:", self.odbior.miejsce_podstawienia)
        print("Godzina:", self.odbior.godzina)

        print("\nOKRES NAJMU:")
        print("Od:", self.okres_najmu.data_rozpoczecia.strftime("%d.%m.%Y"))
        print("Do:", self.okres_najmu.data_zakonczenia.strftime("%d.%m.%Y"))
        print("Liczba dni:", self.okres_najmu.oblicz_liczbe_dni())

        print("\nKOSZT WYNAJMU:")
        print("Cena calkowita:", self.oblicz_cene(), "zl")


segment = Segment("Kompakt", 150)
pojazd = Pojazd("Toyota", "Corolla", segment)
klient = Klient(1, "Jan", "Kowalski", "123456789")
osoba = OsobaOdbierajaca(2, "Adam", "Nowak", "987654321")
odbior = Odbior("Katowice, ul. Warszawska 10", "10:00")

okres = OkresNajmu(
    datetime(2026, 11, 23),
    datetime(2026, 11, 30)
)

umowa = UmowaNajmu(1001, pojazd, klient, osoba, odbior, okres)

umowa.wyswietl_umowe()

input("\nNaciśnij Enter, aby zakończyć...")