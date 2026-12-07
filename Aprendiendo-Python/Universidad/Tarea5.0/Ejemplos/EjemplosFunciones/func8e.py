# Comparar las cadenas antes y después del cambio realizado por las funciones.
import sys


def f1():
    if sys.stdout.isatty():
        print("\033[2J\033[H", end="")


def f2(texto):
    return texto + "  me se ocurre"


def f3(texto):
    return texto + " Jonas se quedo igual, 50%\n\n"


def uso():
    primero = "\n\n=> Haiti se le empeorara la situacion\n\n"
    segundo = "\n\n=> Colera, ya tiene, Tomas, viene por ahi\n\n"

    f1()
    print(primero, end="")
    print(segundo, end="")

    # Una cadena es inmutable: se conserva el texto devuelto por cada función.
    primero = f2(primero)
    segundo = f3(segundo)
    print(primero, end="")
    print(segundo, end="")


if __name__ == "__main__":
    uso()
