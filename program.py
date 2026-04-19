print("1. Kalkulator")
print("2. Konwerter temperatur")
print("3. Średnia ocen")

wybor = input("Wybierz zadanie: ")

# ===== Zadanie 1 =====
if wybor == "1":
    a = float(input("Podaj pierwszą liczbę: "))
    b = float(input("Podaj drugą liczbę: "))
    op = input("Podaj operację (+, -, *, /): ")

    if op == "+":
        print("Wynik:", a + b)
    elif op == "-":
        print("Wynik:", a - b)
    elif op == "*":
        print("Wynik:", a * b)
    elif op == "/":
        if b != 0:
            print("Wynik:", a / b)
        else:
            print("Nie można dzielić przez 0")

# ===== Zadanie 2 =====
elif wybor == "2":
    wybor2 = input("Wybierz: Celsius lub Fahrenheit ")

    if wybor2 == "C":
        c = float(input("Podaj °C: "))
        f = c * 1.8 + 32
        print(c, "°C =", f, "°F")
    elif wybor2 == "F":
        f = float(input("Podaj °F: "))
        c = (f - 32) / 1.8
        print(f, "°F =", c, "°C")

# ===== Zadanie 3 =====
elif wybor == "3":
    n = int(input("Liczba ocen: "))
    suma = 0

    for i in range(n):
        ocena = float(input("Podaj ocenę: "))
        suma = suma + ocena

    srednia = suma / n
    print("Średnia:", round(srednia, 2))

    if srednia >= 3:
        print("Uczeń zdał")
    else:
        print("Uczeń nie zdał")
