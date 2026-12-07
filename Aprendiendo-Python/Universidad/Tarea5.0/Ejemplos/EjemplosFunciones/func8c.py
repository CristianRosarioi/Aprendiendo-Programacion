# Distinguir devolver el texto de mostrarlo.
import sys


def f1():
    if sys.stdout.isatty():
        print("\033[2J\033[H", end="")


def f2():
    return "\n\n=> Haiti se le empeorara la situacion\n\n"


def f3():
    return "\n\n=> Colera, ya tiene, Tomas, viene por ahi\n\n"


def uso():
    f1()
    print(f2(), end="")
    print(f3(), end="")


if __name__ == "__main__":
    uso()
