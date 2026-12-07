# Sigue los datos desde el mensaje «Sumatoria» hasta «Promedio».
def main():
    SIZE = 5
    numeros = [34, 23, 33, 66, 45]
    sumaAcumulada = 0

    for i in range(0, SIZE):
        sumaAcumulada += numeros[i]

    print(f"Sumatoria = {sumaAcumulada:>6}")
    print(f"Promedio  = {float(sumaAcumulada) / SIZE:<6.2f}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
