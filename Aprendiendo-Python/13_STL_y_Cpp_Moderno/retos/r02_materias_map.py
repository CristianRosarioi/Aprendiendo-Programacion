# Una segunda nota para la misma clave sustituye a la anterior.
import sys

# Una lectura por palabra admite tanto espacios como saltos de línea.
palabras = (palabra for linea in sys.stdin for palabra in linea.split())

notas = {}

for i in range(4):
    print("Materia: ", end="", flush=True)
    materia = next(palabras)
    print("Nota: ", end="", flush=True)
    nota = float(next(palabras))

    notas[materia] = nota

suma = 0.0

for materia in sorted(notas):
    print(f"{materia} -> {notas[materia]:.6g}")

    suma += notas[materia]

print(f"Promedio: {suma / len(notas):.6g}")
