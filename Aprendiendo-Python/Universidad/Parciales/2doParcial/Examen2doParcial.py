# Este fue el que yo hice en el aula, pero tuve que corregir varias cosas y abajo esta el otro.
import sys
from dataclasses import dataclass


@dataclass
class Perfumes:
    nombrePerfume: str = ""
    precioPerfume: float = 0.0


def NombredeNegocio():
    print("Accesorios Mashiaj: tu perfumeria preferida")


def main():
    perfume = [Perfumes() for _ in range(5)]

    opcion = 0
    i = 0

    # Datos iniciales de los 5 perfumes
    perfume[0].nombrePerfume = "One Million 3.4 oz"
    perfume[0].precioPerfume = 5000
    perfume[1].nombrePerfume = "Armari Aqua di Gio 3.4 oz"
    perfume[1].precioPerfume = 7500
    perfume[2].nombrePerfume = "Dolce Gabanna Light blue 4.2 oz"
    perfume[2].precioPerfume = 4200
    perfume[3].nombrePerfume = "Nautica Voyage 3.4 oz"
    perfume[3].precioPerfume = 2500
    perfume[4].nombrePerfume = "Valentino Born in roma 3.4 oz"
    perfume[4].precioPerfume = 6500

    print("\nBienvenidos a")
    NombredeNegocio()
    print("+-------------------------------------------------------------+")
    print(f"|  {"Opcion  ":<6}| {"        Perfume":<40}| {" Precio":<8}")
    print("+-------------------------------------------------------------+")

    i = 0

    while i < len(perfume):
        print(
            f"| {i + 1:<8} | {perfume[i].nombrePerfume:<40} | {perfume[i].precioPerfume:<8.2f} |")

        i += 1

    print("+----------+-----------------------------------------------------+")
    print("\n\nSeleccione Una Opcion (1, 2, 3, 4, 5,): ", end="", flush=True)
    opcion = int(leer_palabra())

    if opcion == 1:
        print("\nAqui esta su perfume: One Million 3.4 oz")
    elif opcion == 2:
        print("\nAqui esta su perfume: Armari Aqua di Gio 3.4 oz")
    elif opcion == 3:
        print("\nAqui esta su perfume: Dolce Gabanna Light blue 4.2 oz")
    elif opcion == 4:
        print("\nAqui esta su perfume: Nautica Voyage 3.4 oz")
    elif opcion == 5:
        print("\nAqui esta su perfume: Valentino Born in roma 3.4 oz")
    else:
        print(
            f"\npor favor Presta Atencion a lo que haces: {opcion} NO ESTA ENTRE ESTOS NUMEROS (1,2,3,4,5,)")

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
