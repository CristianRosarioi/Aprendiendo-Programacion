# Sigue duplicarNumero en el programa y observa la salida «Introduzca un numero».
import sys


def main():
    valor = [0]

    print("Introduzca un numero: ", end="", flush=True)
    valor[0] = int(leer_palabra())
    print(f"Antes: {valor[0]}")
    duplicarNumero(valor)
    print(f"Despues: {valor[0]}")

    return 0


def duplicarNumero(numero):
    numero[0] = numero[0] * 2


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
