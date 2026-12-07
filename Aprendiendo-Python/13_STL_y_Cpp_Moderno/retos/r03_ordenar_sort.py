# Ordena cinco calificaciones y cuenta las aprobadas con un predicado.
import sys

# Una lectura por palabra admite tanto espacios como saltos de línea.
palabras = (palabra for linea in sys.stdin for palabra in linea.split())

notas = []

for i in range(5):
    print("Nota: ", end="", flush=True)
    nota = float(next(palabras))
    notas.append(nota)

notas.sort()

for nota in notas:
    print(f"{nota:.6g}")

aprobadas = list(filter(lambda nota: nota >= 70, notas))
print(f"Aprobadas: {len(aprobadas)}")
