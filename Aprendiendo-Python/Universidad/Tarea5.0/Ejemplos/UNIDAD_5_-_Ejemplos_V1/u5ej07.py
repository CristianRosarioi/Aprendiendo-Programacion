# Sigue calculaArea en el programa y observa la salida «El area del triangulo es».
from dataclasses import dataclass


@dataclass
class Triangulo:
    baseNumero: float = 0.0
    altura: float = 0.0


def main():
    # Declaramos una variable tipo Triangulo llamada "tri"
    tri = Triangulo()

    # Ejecutamos la funcion "creaTriangulo" la cual recibe dos
    # valores tipo double (uno para la base, otro para la altura)
    # retornando un valor tipo Triangulo el cual es asignado a la
    # variable "tri"
    tri = creaTriangulo(3.5, 8)

    # Desplegamos por pantalla el area del triangulo colocando
    # la invocacion o llamado de la funcion "calculaArea" como
    # uno de los valores pasados al cout
    print(f"El area del triangulo es: {calculaArea(tri):.6g}")

    return 0


def calculaArea(b):
    return b.baseNumero * b.altura / 2


def creaTriangulo(x, y):
    t = Triangulo()

    t.baseNumero = x
    t.altura = y

    return t


if __name__ == "__main__":
    raise SystemExit(main())
