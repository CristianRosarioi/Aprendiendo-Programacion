# Sigue leePuntuaciones, ordena, calculaPromedio en el programa y observa la salida «Cuantas puntuaciones desea introducir?».
import sys


def main():
    cantidad = 0
    puntuaciones = []
    promedio = 0.0

    # Solicitar la cantidad de puntuaciones
    print("Cuantas puntuaciones desea introducir? ", end="", flush=True)
    cantidad = int(leer_palabra())

    # Validar la cantidad
    while cantidad <= 0:
        print("Cantidad invalida. Introduzca otra: ", end="", flush=True)
        cantidad = int(leer_palabra())

    # Crear el arreglo dinamicamente
    puntuaciones = creaArreglo(cantidad)

    # Leer las puntuaciones
    leePuntuaciones(puntuaciones, cantidad)

    # Ordenar las puntuaciones
    ordena(puntuaciones, cantidad)

    # Calcular el promedio
    promedio = calculaPromedio(puntuaciones, cantidad)

    # Mostrar las puntuaciones ordenadas
    print("\nPUNTUACIONES ORDENADAS")

    for i in range(0, cantidad):
        print(f"{puntuaciones[i]:.6g}")

    # Mostrar el promedio
    print(f"\nPromedio de las puntuaciones: {promedio:.2f}")

    # Liberar la memoria dinamica
    # La memoria se libera cuando el arreglo deja de tener referencias.
    puntuaciones = []

    return 0


def creaArreglo(cantidad):
    arreglo = []
    arreglo = [0.0] * (cantidad)

    return arreglo


def leePuntuaciones(arreglo, cantidad):
    for i in range(0, cantidad):
        print(f"Introduzca la puntuacion {i + 1}: ", end="", flush=True)
        arreglo[i] = float(leer_palabra())


def ordena(arreglo, cantidad):
    swap = False
    temp = 0.0

    while True:
        swap = False

        for i in range(0, cantidad - 1):
            if arreglo[i] > arreglo[i + 1]:
                temp = arreglo[i]
                arreglo[i] = arreglo[i + 1]
                arreglo[i + 1] = temp
                swap = True

        if not swap:
            break


def calculaPromedio(arreglo, cantidad):
    suma = 0
    promedio = 0.0

    for i in range(0, cantidad):
        suma += arreglo[i]

    promedio = suma / cantidad

    return promedio


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
