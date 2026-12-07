# Enunciado: Comparar dos numeros enteros.
import sys


def main():
    primero = 0
    segundo = 0

    # Valores que vamos a comparar.
    print("Dos enteros: ", end="", flush=True)
    primero = int(leer_palabra())
    segundo = int(leer_palabra())

    if primero > segundo:
        print("Primero mayor")
    elif primero < segundo:
        print("Primero menor")
    else:
        print("Iguales")

    # No es mayor ni menor.
    # == seria comparar igualdad; = cambiaria un valor.
    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
