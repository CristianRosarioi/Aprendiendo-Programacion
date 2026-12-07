# Pasar cadenas como argumentos y recibir el resultado.
import sys


def f1():
    if sys.stdout.isatty():
        print("\033[2J\033[H", end="")


def f2(texto):
    return texto


def f3(texto):
    return texto


def uso():
    primero = "\n\n=> Haiti se le empeorara la situacion\n\n"
    segundo = "\n\n=> Colera, ya tiene, Tomas, viene por ahi\n\n"

    f1()
    print(f2(primero), end="")
    print(f3(segundo), end="")


if __name__ == "__main__":
    uso()
