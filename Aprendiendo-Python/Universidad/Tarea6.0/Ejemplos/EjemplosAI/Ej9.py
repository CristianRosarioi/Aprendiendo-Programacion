# Sigue calcularPromedio en el programa y observa la salida «Cuantos estudiantes desea registrar?».
import sys


def main():
    cantidad = 0
    promedio = 0.0
    notas = []

    print("Cuantos estudiantes desea registrar? ", end="", flush=True)
    cantidad = int(leer_palabra())

    while cantidad <= 0:
        print("Cantidad invalida: ", end="", flush=True)
        cantidad = int(leer_palabra())

    # Crear arreglo dinamico
    notas = [0.0] * (cantidad)

    # Registrar las notas
    for i in range(0, cantidad):
        print(f"Introduzca la nota {i + 1}: ", end="", flush=True)
        notas[i] = float(leer_palabra())

    # Calcular el promedio con una funcion
    promedio = calcularPromedio(notas, cantidad)
    print(f"\nPromedio general: {promedio:.2f}")

    # Liberar memoria
    # La memoria se libera cuando el arreglo deja de tener referencias.
    notas = []

    return 0


def calcularPromedio(notas, cantidad):
    suma = 0

    for i in range(0, cantidad):
        suma += notas[i]

    return suma / cantidad


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
