# Sigue los datos desde el mensaje «Entre un numero» hasta «Negativo o Cero».
import sys


def main():
    numero = 0

    print("Entre un numero: ", end="", flush=True)
    numero = int(leer_palabra())

    if numero > 0:
        print("Positivo", end="", flush=True)
    else:
        print("Negativo o Cero", end="", flush=True)

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
