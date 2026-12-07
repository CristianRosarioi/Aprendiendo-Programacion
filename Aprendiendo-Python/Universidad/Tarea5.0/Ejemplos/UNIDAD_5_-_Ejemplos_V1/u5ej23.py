# Sigue imprimeVector en el programa.
import random


def main():
    numeros = []

    numeros = creaVector(5).copy()
    imprimeVector(numeros)

    return 0


def creaVector(cantidad):
    # El generador de números aleatorios ya se inicializa al arrancar.
    numero = 0
    arreglo = []

    for i in range(0, cantidad):
        numero = random.randrange(2147483648) % 100 + 1
        arreglo.append(numero)

    return arreglo


def imprimeVector(arr):
    for i in range(0, len(arr)):
        print(f"{arr[i]}")


if __name__ == "__main__":
    raise SystemExit(main())
