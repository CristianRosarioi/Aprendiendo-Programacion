# Sigue imprimeTriangulo en el programa y observa la salida «Altura».
import random
from dataclasses import dataclass


@dataclass
class Triangulo:
    baseNumero: float = 0.0
    altura: float = 0.0


def main():
    tri1 = creaTriangulo(2.5, 4.8)
    tri2 = creaTrianguloAleatorio()
    imprimeTriangulo(tri1)
    imprimeTriangulo(tri2)

    return 0


def areaTriangulo(triangulo):
    return triangulo.baseNumero * triangulo.altura / 2


def imprimeTriangulo(t):
    print(f"\nBase  : {t.baseNumero:.6g}", end="", flush=True)
    print(f"\nAltura: {t.altura:.6g}", end="", flush=True)
    print(f"\nArea  : {areaTriangulo(t):.6g}")


def creaTrianguloAleatorio():
    # El generador de números aleatorios ya se inicializa al arrancar.
    baseNumero = random.randrange(2147483648) % 10 + 1
    altura = random.randrange(2147483648) % 15 + 1
    t = Triangulo(baseNumero, altura)

    return t


def creaTriangulo(baseNumero, altura):
    t = Triangulo(baseNumero, altura)

    return t


if __name__ == "__main__":
    raise SystemExit(main())
