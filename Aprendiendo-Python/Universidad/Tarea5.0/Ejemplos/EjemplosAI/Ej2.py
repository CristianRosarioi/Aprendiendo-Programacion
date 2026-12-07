# Sigue mostrarEdad en el programa y observa la salida «Su edad es».
import sys


def mostrarEdad(edad):
    print(f"Su edad es: {edad}")


def main():
    edadUsuario = 0

    print("Introduzca su edad: ", end="", flush=True)
    edadUsuario = int(leer_palabra())
    mostrarEdad(edadUsuario)

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
