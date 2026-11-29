liczba_ocen = int(input("Podaj liczbę ocen: "))
suma = 0

for i in range(1, liczba_ocen + 1):
    ocena = float(input("Podaj ocenę " + str(i) + ": "))

    suma = suma + ocena

srednia = suma / liczba_ocen

print("Średnia ocen:", srednia)

if srednia >= 3.0:
    print("Uczeń zaliczył przedmiot")
else:
    print("Uczeń nie zaliczył przedmiotu")