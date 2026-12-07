# Guarda cuatro notas por índice y acumula su suma para obtener el promedio.
import sys

# Una lectura por palabra admite tanto espacios como saltos de línea.
palabras = (palabra for linea in sys.stdin for palabra in linea.split())

TOTAL = 4
notas = [0.0] * TOTAL
suma = 0.0

for i in range(TOTAL):
    print(
        f"Ingrese la calificacion de la materia {i + 1}: ", end="", flush=True)
    notas[i] = float(next(palabras))

    suma += notas[i]

promedio = suma / TOTAL

print("\n--- Notas del semestre ---")

for i in range(TOTAL):
    print(f"Materia {i + 1}: {notas[i]:.6g}")

print(f"Promedio final: {promedio:.6g}")

if promedio >= 90:
    letra = "A"
elif promedio >= 80:
    letra = "B"
elif promedio >= 70:
    letra = "C"
else:
    letra = "F"

print(f"Calificacion: {letra}")
