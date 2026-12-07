# Sigue los datos desde el mensaje «Cantidad de elementos».
import sys


def main():
    cantidad = 0
    arreglo = []

    print("Cantidad de elementos: ", end="", flush=True)
    cantidad = int(leer_palabra())

    arreglo = [0] * (cantidad)

    # inicializar cada elemento
    for i in range(0, cantidad):
        arreglo[i] = 0

    # arreglo[i] = 0;
    # imprimir el arreglo
    for i in range(0, cantidad):
        print(f"[{i}]: {arreglo[i]}")

    # La memoria se libera cuando el arreglo deja de tener referencias.
    arreglo = []

    # arreglo = NULL;
    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
