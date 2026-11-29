wybor = input("Wybierz konwersję (C lub F): ")

temperatura = float(input("Podaj temperaturę: "))

if wybor == "C" or wybor == "c":
    wynik = temperatura * 1.8 + 32
    print("Temperatura w Fahrenheitach:", wynik)

elif wybor == "F" or wybor == "f":
    wynik = (temperatura - 32) / 1.8
    print("Temperatura w Celsjuszach:", wynik)
else:
    print("Nieprawidłowy wybór")