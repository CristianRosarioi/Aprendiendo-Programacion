# Sigue notaValida en el programa y observa la salida «Introduzca una nota de 0 a 100».
import sys


def notaValida(nota):
    if (nota >= 0) and (nota <= 100):
        return True

    return False


def main():
    nota = 0.0

    print("Introduzca una nota de 0 a 100: ", end="", flush=True)
    nota = float(leer_palabra())

    while not (notaValida(nota)):
        print("Nota invalida. Intente otra vez: ", end="", flush=True)
        nota = float(leer_palabra())

    print("La nota introducida es valida.")

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
