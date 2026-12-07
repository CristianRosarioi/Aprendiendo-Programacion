# Sigue leeArreglo, imprimeArreglo en el programa y observa la salida «Entre cuatro numeros enteros positivos».
import sys
import random


def main():
    SIZE = 4
    numeros = [0] * SIZE

    leeArreglo(numeros, SIZE)

    newArr1 = []
    newArr2 = []
    newArr3 = []
    newArr4 = []

    newArr1 = creaArreglo(numeros[0])
    newArr2 = creaArreglo(numeros[1])
    newArr3 = creaArreglo(numeros[2])
    newArr4 = creaArreglo(numeros[3])
    imprimeArreglo(newArr1, numeros[0])
    imprimeArreglo(newArr2, numeros[1])
    imprimeArreglo(newArr3, numeros[2])
    imprimeArreglo(newArr4, numeros[3])

    # La memoria se libera cuando el arreglo deja de tener referencias.
    # La memoria se libera cuando el arreglo deja de tener referencias.
    # La memoria se libera cuando el arreglo deja de tener referencias.
    # La memoria se libera cuando el arreglo deja de tener referencias.
    newArr1 = []
    newArr2 = []
    newArr3 = []
    newArr4 = []

    return 0


def leeArreglo(arr, size):
    print("Entre cuatro numeros enteros positivos.\n\n", end="", flush=True)

    for contador in range(0, size):
        while True:
            print(f"Entre el elemento {(contador + 1)}: ", end="", flush=True)
            arr[contador] = int(leer_palabra())

            if not (arr[contador] <= 0):
                break


def imprimeArreglo(arr, size):
    print(f"\n\nArreglo de <{size}> elementos:\n ", end="", flush=True)

    for contador in range(0, size):
        print(f"{arr[contador]}   ", end="", flush=True)


def creaArreglo(size):
    arr = []

    # Arreglo para almacenar los numeros
    # Retorna NULL si size es cero o negativo
    if size <= 0:
        return None

    # Asigna dinamicamente el arreglo
    arr = [0] * (size)

    if arr != None:
        # Coloca la semilla para la generacion aleatoria
        # de los numeros
        # El generador de números aleatorios ya se inicializa al arrancar.
        # Poblar el arreglo con numeros aleatorios
        for contador in range(0, size):
            arr[contador] = 1 + residuo(random.randrange(2147483648), size)

    # retorna el puntero
    return arr


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())


def residuo(a, b):
    # En C++ el signo del residuo es el del dividendo.
    resto = abs(a) % abs(b)

    return -resto if a < 0 else resto


if __name__ == "__main__":
    raise SystemExit(main())
