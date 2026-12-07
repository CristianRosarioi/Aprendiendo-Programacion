# Ejecuta una sola opción del menú, incluido el caso inválido.
import sys

# Una lectura por palabra admite tanto espacios como saltos de línea.
palabras = (palabra for linea in sys.stdin for palabra in linea.split())

print("1. Ver notas")
print("2. Ver horario")
print("3. Salir")
print("Elija una opcion: ", end="", flush=True)
opcion = int(next(palabras))

match opcion:
    case 1:
        print("Mostrando notas...")
    case 2:
        print("Mostrando horario...")
    case 3:
        print("Hasta luego")
    case _:
        print("Opcion invalida")
