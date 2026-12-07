# Sigue calcAreaFigura, calcAreaFigura en el programa.
from dataclasses import dataclass


@dataclass
class Rectangulo:
    ancho: float = 0.0
    altura: float = 0.0


@dataclass
class Triangulo:
    baseNumero: float = 0.0
    altura: float = 0.0


def main():
    tri = Triangulo(10.0, 15.0)
    rec = Rectangulo(15.5, 21.3)
    print(f"{areaTriangulo(tri):.6g}")
    print(f"{areaRectangulo(rec):.6g}")

    return 0


def areaTriangulo(t):
    return t.baseNumero * t.altura / 2


def areaRectangulo(r):
    return r.ancho * r.altura


if __name__ == "__main__":
    raise SystemExit(main())
