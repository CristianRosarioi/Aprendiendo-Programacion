# Sigue los datos desde el mensaje «Valor de fila» hasta «| Suma».
import sys


def main():
    FILAS = 2
    COLUMNAS = 3

    tabla = [[0.0] * COLUMNAS for _ in range(FILAS)]

    sumaFila = 0.0
    fila = 0
    columna = 0
    fila = 0

    while fila < FILAS:
        columna = 0

        while columna < COLUMNAS:
            print(
                f"Valor de fila {fila + 1}, columna {columna + 1}: ", end="", flush=True)
            tabla[fila][columna] = float(leer_palabra())

            columna += 1

        fila += 1

    print("\nTabla y suma de cada fila:")

    fila = 0

    while fila < FILAS:
        sumaFila = 0
        columna = 0

        while columna < COLUMNAS:
            print(f"{tabla[fila][columna]:.6g} ", end="", flush=True)

            sumaFila += tabla[fila][columna]
            columna += 1

        print(f"| Suma: {sumaFila:.6g}")

        fila += 1

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
