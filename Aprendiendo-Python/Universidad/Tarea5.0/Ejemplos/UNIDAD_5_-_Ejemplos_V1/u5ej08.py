# Sigue imprimeVector en el programa.
import random


def main():
    numeros = creaVector(10, 50)
    imprimeVector(numeros)

    return 0


def creaVector(cantidad, limite):
    # El generador de números aleatorios ya se inicializa al arrancar.
    temp = []
    numero = 0

    for i in range(0, cantidad):
        numero = residuo(random.randrange(2147483648), limite) + 1
        temp.append(numero)

    return temp


def imprimeVector(v):
    ite = 0

    while ite != len(v):
        print(f"{v[ite]}")

        ite += 1


def residuo(a, b):
    # En C++ el signo del residuo es el del dividendo.
    resto = abs(a) % abs(b)

    return -resto if a < 0 else resto


if __name__ == "__main__":
    raise SystemExit(main())
