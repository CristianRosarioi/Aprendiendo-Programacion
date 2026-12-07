# Sigue leeVentas, totalVentas en el programa y observa la salida «Las ventas totales del ano so».
import sys


def main():
    CANTIDAD = 4
    ventas = [0.0] * CANTIDAD

    leeVentas(ventas, CANTIDAD)
    print(
        f"Las ventas totales del ano son: {totalVentas(ventas, CANTIDAD):.2f}")

    return 0


def leeVentas(arr, size):
    indiceArr = 0

    for i in range(0, size):
        print(f"Entre las ventas para el Q{(i + 1)}: ", end="", flush=True)
        arr[indiceArr + i] = float(leer_palabra())

        # cin << *arr++;


def totalVentas(arr, size):
    indiceArr = 0
    sumaAcumulada = 0.0

    for i in range(0, size):
        sumaAcumulada += arr[indiceArr]
        indiceArr += 1

    return sumaAcumulada


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
