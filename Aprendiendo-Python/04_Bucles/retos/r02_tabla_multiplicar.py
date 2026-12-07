# Recorre los multiplicadores del 1 al 10, incluidos ambos extremos.
import sys

# Una lectura por palabra admite tanto espacios como saltos de línea.
palabras = (palabra for linea in sys.stdin for palabra in linea.split())

print("Numero: ", end="", flush=True)
numero = int(next(palabras))

for i in range(1, 11):
    print(f"{numero} x {i} = {numero * i}")
