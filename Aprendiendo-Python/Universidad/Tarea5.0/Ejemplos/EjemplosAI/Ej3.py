# Sigue sumar en el programa y observa la salida «Primer numero».
import sys


def sumar(a, b):
    resultado = 0
    resultado = a + b

    return resultado


def main():
    numero1 = 0
    numero2 = 0
    total = 0

    print("Primer numero: ", end="", flush=True)
    numero1 = int(leer_palabra())
    print("Segundo numero: ", end="", flush=True)
    numero2 = int(leer_palabra())
    total = sumar(numero1, numero2)
    print(f"La suma es: {total}")

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
