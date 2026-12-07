# Sigue imprimeTriangulo en el programa y observa la salida «Altura».
from dataclasses import dataclass


@dataclass
class Triangulo:
    baseNumero: float = 0.0
    altura: float = 0.0


def main():
    tri1 = Triangulo(2.5, 4.8)
    tri2 = Triangulo(6.3, 9.2)
    imprimeTriangulo(tri1)
    imprimeTriangulo(tri2)

    return 0


def areaTriangulo(triangulo):
    return triangulo.baseNumero * triangulo.altura / 2


def imprimeTriangulo(t):
    print(f"\nBase  : {t.baseNumero:.6g}", end="", flush=True)
    print(f"\nAltura: {t.altura:.6g}", end="", flush=True)
    print(f"\nArea  : {areaTriangulo(t):.6g}")


if __name__ == "__main__":
    raise SystemExit(main())
