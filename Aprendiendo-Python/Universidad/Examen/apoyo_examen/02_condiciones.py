# Enunciado: Comparar dos enteros y decir si el primero es mayor, menor o igual. Conceptos: if, else if, else; relaciones >, <, ==.
import sys


def main():
    primero = 0

    # Número situado a la izquierda de las comparaciones.
    segundo = 0

    # Número contra el que se compara el primero.
    print("Primer entero: ", end="", flush=True)
    primero = int(leer_palabra())
    print("Segundo entero: ", end="", flush=True)
    segundo = int(leer_palabra())

    # Solo se ejecuta una rama: al cumplirse una, se omiten las demás.
    if primero > segundo:
        print("El primero es mayor que el segundo.")
    elif primero < segundo:
        print("El primero es menor que el segundo.")
    else:
        # Si no es mayor ni menor, necesariamente primero == segundo.
        print("Son iguales.")

    # == compara valores; = guarda un nuevo valor en una variable.
    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
