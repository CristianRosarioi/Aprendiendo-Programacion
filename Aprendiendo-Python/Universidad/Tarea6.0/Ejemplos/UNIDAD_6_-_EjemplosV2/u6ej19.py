# Sigue los datos desde el mensaje «Cuantos numeros?».
import sys
import random


def main():
    numeros = []
    cantidad = 0

    while True:
        print("Cuantos numeros? ", end="", flush=True)
        cantidad = int(leer_palabra())

        if cantidad == 0:
            break

        if not (cantidad < 0):
            break

    numeros = [0] * (cantidad)

    # El generador de números aleatorios ya se inicializa al arrancar.
    for i in range(0, cantidad):
        numeros[i] = random.randrange(2147483648) % 100 + 1

    print()

    for i in range(0, cantidad):
        print(f"{numeros[i]}")

    # La memoria se libera cuando el arreglo deja de tener referencias.
    numeros = []

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
