# Sigue los datos desde el mensaje «Direccion punteroA» hasta «punteroA es MENOR que punteroB». Las ubicaciones se muestran como etiquetas de variable e índice.
def main():
    SIZE = 5
    numeros = [31, 19, 14, 74, 9]
    numerosPtr = numeros
    punteroA = numerosPtr
    indicePunteroA = 1
    punteroB = numerosPtr
    indicePunteroB = 4

    print(f"Direccion punteroA: numeros[{indicePunteroA}]")
    print(f"Direccion punteroB: numeros[{indicePunteroB}]")
    print()

    if indicePunteroA > indicePunteroB:
        print("punteroA es MAYOR que punteroB", end="", flush=True)
    elif indicePunteroA == indicePunteroB:
        print("puntero es IGUAL que punteroB", end="", flush=True)
    else:
        print("punteroA es MENOR que punteroB", end="", flush=True)

    print()

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
