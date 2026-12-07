# Sigue mostrarArreglo en el programa y observa la salida «Introduzca el tamano del arreglo».
import sys


def main():
    tamanoActual = 0
    nuevoTamano = 0
    numeros = []
    nuevoArreglo = []

    # Solicitar el tamaño del arreglo original
    print("Introduzca el tamano del arreglo: ", end="", flush=True)
    tamanoActual = int(leer_palabra())

    # Validar el tamaño
    while tamanoActual <= 0:
        print("Tamano invalido. Introduzca otro: ", end="", flush=True)
        tamanoActual = int(leer_palabra())

    # Crear el arreglo original
    numeros = [0] * (tamanoActual)

    # Registrar los valores
    for i in range(0, tamanoActual):
        print(f"Introduzca el numero {i + 1}: ", end="", flush=True)
        numeros[i] = int(leer_palabra())

    # Mostrar el arreglo original
    print("\nARREGLO ORIGINAL")
    mostrarArreglo(numeros, tamanoActual)

    # Solicitar el nuevo tamaño
    print("\nIntroduzca el nuevo tamano del arreglo: ", end="", flush=True)
    nuevoTamano = int(leer_palabra())

    # Validar el nuevo tamaño
    while nuevoTamano <= 0:
        print("Tamano invalido. Introduzca otro: ", end="", flush=True)
        nuevoTamano = int(leer_palabra())

    # Llamar a la funcion para redimensionar
    nuevoArreglo = redimensionarArreglo(numeros, tamanoActual, nuevoTamano)

    # Mostrar el nuevo arreglo
    print("\nARREGLO REDIMENSIONADO")
    mostrarArreglo(nuevoArreglo, nuevoTamano)

    # Liberar la memoria de los dos arreglos
    # La memoria se libera cuando el arreglo deja de tener referencias.
    # La memoria se libera cuando el arreglo deja de tener referencias.
    numeros = []
    nuevoArreglo = []

    return 0


def redimensionarArreglo(arreglo, tamanoActual, nuevoTamano):
    # Crear un nuevo arreglo dinamico
    nuevo = [0] * (nuevoTamano)

    # Inicializar todas las posiciones en cero
    for i in range(0, nuevoTamano):
        nuevo[i] = 0

    # Determinar cuantos elementos podemos copiar
    cantidadCopiar = 0

    if nuevoTamano < tamanoActual:
        cantidadCopiar = nuevoTamano
    else:
        cantidadCopiar = tamanoActual

    # Copiar los elementos del arreglo original
    for i in range(0, cantidadCopiar):
        nuevo[i] = arreglo[i]

    # Devolver el puntero al nuevo arreglo
    return nuevo


def mostrarArreglo(arreglo, tamano):
    for i in range(0, tamano):
        print(f"{arreglo[i]} ", end="", flush=True)

    print()


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
