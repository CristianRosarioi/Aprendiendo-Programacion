# Sigue imprimeRectangulos, dibujaRectangulo en el programa.
import random
import copy
from dataclasses import dataclass


@dataclass
class Rectangulo:
    ancho: int = 0
    altura: int = 0


def main():
    rectangulos = creaRectangulos(5)
    imprimeRectangulos(rectangulos)

    return 0


def creaRectangulos(cantidad):
    temp = []

    r = Rectangulo()

    # El generador de números aleatorios ya se inicializa al arrancar.
    ANCHO = 40
    ALTURA = 15

    for i in range(0, cantidad):
        r.ancho = residuo(random.randrange(2147483648), ANCHO) + 1
        r.altura = residuo(random.randrange(2147483648), ALTURA) + 1
        temp.append(copy.deepcopy(r))

    return temp


def imprimeRectangulos(rects):
    caracteres = ['#', '$', '@', '*', '&', '~']

    # El generador de números aleatorios ya se inicializa al arrancar.
    for i in range(0, len(rects)):
        dibujaRectangulo(
            rects[i], caracteres[random.randrange(2147483648) % 6])


def dibujaRectangulo(r, letra):
    for fila in range(0, r.altura):
        for columna in range(0, r.ancho):
            print(f"{letra}", end="", flush=True)

        print()

    print("\n")


def residuo(a, b):
    # En C++ el signo del residuo es el del dividendo.
    resto = abs(a) % abs(b)

    return -resto if a < 0 else resto


if __name__ == "__main__":
    raise SystemExit(main())
