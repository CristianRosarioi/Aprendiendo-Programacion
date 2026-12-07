# Enunciado: Mostrar la tabla de multiplicar del 1 al 10.
import sys


def main():
    numero = 0

    # Numero elegido al ejecutar.
    print("Numero: ", end="", flush=True)
    numero = int(leer_palabra())

    # Inicio 1; <= incluye 10; ++ aumenta el factor en uno.
    for factor in range(1, 10 + 1):
        print(f"{numero} x {factor} = {numero * factor}")

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
