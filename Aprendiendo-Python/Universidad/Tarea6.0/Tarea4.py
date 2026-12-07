# Sigue leerNumeros, mostrarArreglo en el programa y observa la salida «Cuantos numeros desea introducir?».
import sys


def main():
    cantidad = 0
    numeros = []
    invertido = []

    # Solicitar la cantidad de numeros
    print("Cuantos numeros desea introducir? ", end="", flush=True)
    cantidad = int(leer_palabra())

    # Validar la cantidad
    while cantidad <= 0:
        print("Cantidad invalida. Introduzca otra: ", end="", flush=True)
        cantidad = int(leer_palabra())

    # Crear el arreglo original dinamicamente
    numeros = [0] * (cantidad)

    # Registrar los numeros
    leerNumeros(numeros, cantidad)

    # Crear la copia invertida
    invertido = invertirArreglo(numeros, cantidad)

    # Mostrar el arreglo original
    print("\nARREGLO ORIGINAL")
    mostrarArreglo(numeros, cantidad)

    # Mostrar el arreglo invertido
    print("\nARREGLO INVERTIDO")
    mostrarArreglo(invertido, cantidad)

    # Liberar la memoria dinamica
    # La memoria se libera cuando el arreglo deja de tener referencias.
    # La memoria se libera cuando el arreglo deja de tener referencias.
    numeros = []
    invertido = []

    return 0


def leerNumeros(arreglo, cantidad):
    for i in range(0, cantidad):
        print(f"Introduzca el numero {i + 1}: ", end="", flush=True)
        arreglo[i] = int(leer_palabra())


def invertirArreglo(arreglo, cantidad):
    # Crear un nuevo arreglo dinamico
    nuevo = [0] * (cantidad)

    # Copiar los elementos en orden inverso
    for i in range(0, cantidad):
        nuevo[i] = arreglo[cantidad - 1 - i]

    # Devolver el puntero al nuevo arreglo
    return nuevo


def mostrarArreglo(arreglo, cantidad):
    for i in range(0, cantidad):
        print(f"{arreglo[i]} ", end="", flush=True)

    print()


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
