# Sigue imprimeArreglo en el programa y observa la salida «Aqui esta el contenido de los arreglos originales».
def main():
    # Define constantes para el tamano de cada arreglo a duplicar
    SIZE1 = 5
    SIZE2 = 7
    SIZE3 = 10

    # Define tres arreglos de tamanos diferentes
    array1 = [100, 200, 300, 400, 500]
    array2 = [10, 20, 30, 40, 50, 60, 70]
    array3 = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10]

    # Define tres punteros para poder recibir los arreglos duplicados
    dup1 = []
    dup2 = []
    dup3 = []

    # Duplica los arreglos
    dup1 = duplicaArreglo(array1, SIZE1)
    dup2 = duplicaArreglo(array2, SIZE2)
    dup3 = duplicaArreglo(array3, SIZE3)

    # Despliega los arreglos originales
    print("Aqui esta el contenido de los arreglos originales:\n", end="", flush=True)
    imprimeArreglo(array1, SIZE1)
    imprimeArreglo(array2, SIZE2)
    imprimeArreglo(array3, SIZE3)

    # Despliega los nuevos arreglos
    print("\nAqui esta el contenido de los nuevos arreglos:\n", end="", flush=True)
    imprimeArreglo(dup1, SIZE1)
    imprimeArreglo(dup2, SIZE2)
    imprimeArreglo(dup3, SIZE3)

    # Libera la memoria dinamicamente asignada
    # La memoria se libera cuando el arreglo deja de tener referencias.
    # La memoria se libera cuando el arreglo deja de tener referencias.
    # La memoria se libera cuando el arreglo deja de tener referencias.
    dup1 = []
    dup2 = []
    dup3 = []

    return 0


def duplicaArreglo(arr, size):
    indiceArr = 0
    newArray = []
    indiceNewArray = 0

    # Valida el tamano del arreglo.  Si es cero o negativo retorna null
    if size <= 0:
        return None

    # Asigna de forma dinamica el nuevo arreglo
    newArray = [0] * (size)

    # Copia el contenido del arreglo argumento al nuevo arreglo
    for index in range(0, size):
        newArray[indiceNewArray + index] = arr[indiceArr + index]

    # *newArray++ = *arr++;
    # Retorna el puntero que apunta al nuevo arreglo
    return newArray


def imprimeArreglo(arr, size):
    for index in range(0, size):
        print(f"{arr[index]} ", end="", flush=True)

    print()


if __name__ == "__main__":
    raise SystemExit(main())
