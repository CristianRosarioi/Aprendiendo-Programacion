# Sigue los datos desde el mensaje «El area del triangulo es».
from dataclasses import dataclass


@dataclass
class Triangulo:
    baseNumero: float = 0.0
    altura: float = 0.0


def main():
    triangulo = Triangulo(7.0, 7.5)

    area = 0.0
    area = (triangulo.baseNumero * triangulo.altura) / 2

    print(f"El area del triangulo es: {area:.6g}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
