# Tras leer tres estudiantes, conserva el primero en caso de empate en la mayor nota.
import sys

# Una lectura por palabra admite tanto espacios como saltos de línea.
palabras = (palabra for linea in sys.stdin for palabra in linea.split())

from dataclasses import dataclass


@dataclass
class Estudiante:
    nombre: str
    nota: float


grupo = []

for i in range(3):
    print("Nombre: ", end="", flush=True)
    nombre = next(palabras)
    print("Nota: ", end="", flush=True)
    nota = float(next(palabras))
    grupo.append(Estudiante(nombre, nota))

mayor = grupo[0]
suma = 0.0

for estudiante in grupo:
    suma += estudiante.nota

    if estudiante.nota > mayor.nota:
        mayor = estudiante

print(f"Promedio: {suma / len(grupo):.6g}")
print(f"Mayor nota: {mayor.nombre}")
