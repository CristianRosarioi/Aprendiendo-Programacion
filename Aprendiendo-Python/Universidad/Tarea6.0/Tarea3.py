# Sigue leerNumeros, calcularModa en el programa y observa la salida «Cuantos numeros desea introducir?».
import sys


def main():
    cantidad = 0
    moda = 0
    numeros = []

    # Solicitar la cantidad de numeros
    print("Cuantos numeros desea introducir? ", end="", flush=True)
    cantidad = int(leer_palabra())

    # Validar la cantidad
    while cantidad <= 0:
        print("Cantidad invalida. Introduzca otra: ", end="", flush=True)
        cantidad = int(leer_palabra())

    # Crear el arreglo dinamico
    numeros = [0] * (cantidad)

    # Llamar a la funcion para registrar los numeros
    leerNumeros(numeros, cantidad)

    # Calcular la moda
    moda = calcularModa(numeros, cantidad)

    # Mostrar los numeros introducidos
    print("\nNUMEROS INTRODUCIDOS")

    for i in range(0, cantidad):
        print(f"{numeros[i]} ", end="", flush=True)

    print()

    # Mostrar el resultado
    if moda == -1:
        print("\nEl arreglo no tiene moda.")
    else:
        print(f"\nLa moda del arreglo es: {moda}")

    # Liberar la memoria dinamica
    # La memoria se libera cuando el arreglo deja de tener referencias.
    numeros = []

    return 0


def leerNumeros(arreglo, cantidad):
    for i in range(0, cantidad):
        print(f"Introduzca el numero {i + 1}: ", end="", flush=True)
        arreglo[i] = int(leer_palabra())

        # Validar que el numero sea positivo
        while arreglo[i] <= 0:
            print("Numero invalido. Introduzca uno positivo: ", end="", flush=True)
            arreglo[i] = int(leer_palabra())


def calcularModa(arreglo, cantidad):
    moda = -1
    mayorFrecuencia = 1
    frecuencia = 0

    # Recorrer cada numero del arreglo
    for i in range(0, cantidad):
        frecuencia = 0

        # Comparar el numero actual con todos los demas
        for j in range(0, cantidad):
            if arreglo[i] == arreglo[j]:
                frecuencia += 1

        # Actualizar la moda si encontramos
        # un numero con mayor frecuencia
        if frecuencia > mayorFrecuencia:
            mayorFrecuencia = frecuencia
            moda = arreglo[i]

    return moda


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
