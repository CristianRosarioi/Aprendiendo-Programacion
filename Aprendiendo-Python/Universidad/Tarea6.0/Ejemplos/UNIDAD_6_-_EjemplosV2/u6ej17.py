# Práctica u6ej17: sigue los argumentos, los valores iniciales y el resultado del código.
from dataclasses import dataclass


@dataclass
class Hotel:
    nombre: str = ""
    estrellas: int = 0


def main():
    puntero = []

    hotel = Hotel("Royalton", 5)

    pelicula = ["Interstellar"]
    valor = 1991
    puntero = pelicula

    # puntero = &valor;
    # puntero = &hotel;
    textoPtr = puntero

    print(f"{textoPtr[0]}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
