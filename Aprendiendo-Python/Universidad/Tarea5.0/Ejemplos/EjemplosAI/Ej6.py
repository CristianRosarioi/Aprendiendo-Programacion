# Sigue mostrarTabla en el programa y observa la salida «Introduzca un numero».
import sys


def mostrarTabla(numero):
    for i in range(1, 12 + 1):
        print(f"{numero} x {i} = {numero * i}")


def main():
    numero = 0

    print("Introduzca un numero: ", end="", flush=True)
    numero = int(leer_palabra())
    mostrarTabla(numero)

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
