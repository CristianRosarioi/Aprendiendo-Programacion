# Guarda cuatro notas por índice y acumula su suma para obtener el promedio.
import sys

# Una lectura por palabra admite tanto espacios como saltos de línea.
palabras = (palabra for linea in sys.stdin for palabra in linea.split())

TOTAL = 4
notas = [0.0] * TOTAL
suma = 0.0

for i in range(TOTAL):
    print(f"Nota {i + 1}: ", end="", flush=True)
    notas[i] = float(next(palabras))

    suma += notas[i]

promedio = suma / TOTAL

print("\n--- Notas ---")

for i in range(TOTAL):
    print(f"Nota {i + 1}: {notas[i]:.6g}")

print(f"Promedio: {promedio:.6g}")
