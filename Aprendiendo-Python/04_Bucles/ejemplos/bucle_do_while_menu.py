# Muestra el menú al menos una vez y termina solo con la opción 3.
import sys

# Una lectura por palabra admite tanto espacios como saltos de línea.
palabras = (palabra for linea in sys.stdin for palabra in linea.split())

while True:
    print("Menu:")
    print("1. Notas")
    print("2. Horario")
    print("3. Salir")
    print("Opcion: ", end="", flush=True)
    opcion = int(next(palabras))

    if opcion == 3:
        break

    if opcion < 1 or opcion > 3:
        print("Opcion invalida, intente de nuevo.")

print("Hasta luego")
