# Cuenta las notas de al menos 70 y calcula la media de todas las materias.
import sys

# Una lectura por palabra admite tanto espacios como saltos de línea.
palabras = (palabra for linea in sys.stdin for palabra in linea.split())

print("Cantidad de materias: ", end="", flush=True)
cantidad = int(next(palabras))

notas = []

for i in range(cantidad):
    print("Nota: ", end="", flush=True)
    nota = float(next(palabras))
    notas.append(nota)

aprobadas = 0

for nota in notas:
    if nota >= 70:
        aprobadas += 1

print(f"Materias: {len(notas)}")
print(f"Aprobadas: {aprobadas}")

if notas:
    print(f"Promedio: {sum(notas) / len(notas):.6g}")
else:
    print("Sin notas para promediar")
