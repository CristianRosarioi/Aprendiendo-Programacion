# Separar presentación y mensajes en funciones sin retorno.
import sys


def f1():
    if sys.stdout.isatty():
        print("\033[2J\033[H", end="")


def f2():
    print("\n\n=> Haiti se le empeorara la situacion\n\n", end="")


def f3():
    print("\n\n=> Colera, ya tiene, Tomas, viene por ahi\n\n", end="")


def uso():
    f1()
    f2()
    f3()


if __name__ == "__main__":
    uso()
