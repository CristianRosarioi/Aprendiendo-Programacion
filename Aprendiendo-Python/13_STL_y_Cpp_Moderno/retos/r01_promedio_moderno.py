# Acumula las cuatro notas recorriendo los valores directamente.
import sys

# Una lectura por palabra admite tanto espacios como saltos de línea.
palabras = (palabra for linea in sys.stdin for palabra in linea.split())

notas = []

for i in range(4):
    print("Nota: ", end="", flush=True)
    nota = float(next(palabras))
    notas.append(nota)

suma = 0.0

for nota in notas:
    suma += nota

print(f"Promedio: {suma / len(notas):.6g}")
