# Sigue los datos desde el mensaje «Imprimiendo arreglo del primero al ultimo» hasta «Imprimiendo arreglo del ultimo al primero».
def main():
    SIZE = 5
    numeros = [31, 19, 14, 74, 9]
    numerosPtr = numeros
    indiceNumerosPtr = 0

    print("Imprimiendo arreglo del primero al ultimo\n", end="", flush=True)

    indice = 0

    while indice < SIZE:
        print(
            f"[{indice}] (numeros[{indiceNumerosPtr}]): {numerosPtr[indiceNumerosPtr]}")

        indice += 1
        indiceNumerosPtr += 1

    print("\nImprimiendo arreglo del ultimo al primero\n", end="", flush=True)

    indice = SIZE - 1
    indiceNumerosPtr -= 1

    while indice >= 0:
        print(
            f"[{indice}] (numeros[{indiceNumerosPtr}]): {numerosPtr[indiceNumerosPtr]}")

        indice -= 1
        indiceNumerosPtr -= 1

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
