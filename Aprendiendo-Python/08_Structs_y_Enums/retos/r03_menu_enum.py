# Los valores de la enumeración corresponden a las cuatro opciones del menú.
import sys

# Una lectura por palabra admite tanto espacios como saltos de línea.
palabras = (palabra for linea in sys.stdin for palabra in linea.split())

from enum import IntEnum


class Opcion(IntEnum):
    LISTAR = 1
    AGREGAR = 2
    ELIMINAR = 3
    SALIR = 4


while True:
    print("1. Listar  2. Agregar  3. Eliminar  4. Salir")
    print("Opcion: ", end="", flush=True)
    numero = int(next(palabras))

    if numero == Opcion.LISTAR:
        print("Mostrando lista...")
    elif numero == Opcion.AGREGAR:
        print("Agregando...")
    elif numero == Opcion.ELIMINAR:
        print("Eliminando...")
    elif numero == Opcion.SALIR:
        print("Hasta luego")
        break
    else:
        print("Opcion invalida")
