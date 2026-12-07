# Sigue getSize, print en el programa y observa la salida «Cuantos numeros?».
import sys
import random


def main():
    cantidad = getSize()

    if cantidad > 0:
        numeros = create(cantidad)
        mostrar(numeros, cantidad)

    return 0


def getSize():
    cantidad = 0

    while True:
        print("Cuantos numeros? ", end="", flush=True)
        cantidad = int(leer_palabra())

        if cantidad == 0:
            break

        if not (cantidad < 0):
            break

    return cantidad


def create(qty):
    numeros = []
    numeros = [0] * (qty)

    # El generador de números aleatorios ya se inicializa al arrancar.
    for i in range(0, qty):
        numeros[i] = random.randrange(2147483648) % 100 + 1

    return numeros


def mostrar(nums, qty):
    print()

    for i in range(0, qty):
        print(f"{nums[i]}")


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
