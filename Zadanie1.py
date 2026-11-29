liczba1 = float(input("Podaj pierwszą liczbę: "))
liczba2 = float(input("Podaj drugą liczbę: "))

dzialanie = input("Wybierz działanie (+, -, *, /): ")

if dzialanie == "+":
    wynik = liczba1 + liczba2
elif dzialanie == "-":
    wynik = liczba1 - liczba2
elif dzialanie == "*":
    wynik = liczba1 * liczba2
elif dzialanie == "/":
    if liczba2 != 0:
        wynik = liczba1 / liczba2
    else:
        print("Nie można dzielić przez zero")
        exit()
else:
    print("Nieprawidłowe działanie")
    exit()

print("Wynik:", wynik)
