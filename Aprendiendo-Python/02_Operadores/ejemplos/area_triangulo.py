# Multiplica las dos dimensiones y divide entre dos.
import sys

# Una lectura por palabra admite tanto espacios como saltos de línea.
palabras = (palabra for linea in sys.stdin for palabra in linea.split())

print("INTRODUZCA LOS SIGUIENTES DATOS\n")
print("Base  : ", end="", flush=True)
baseTriangulo = float(next(palabras))
print("Altura: ", end="", flush=True)
altura = float(next(palabras))

area = baseTriangulo * altura / 2

print(f"\n\nEl area del triangulo es: {area:.6g}")
