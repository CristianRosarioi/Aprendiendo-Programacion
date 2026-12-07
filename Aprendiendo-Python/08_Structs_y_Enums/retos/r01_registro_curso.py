# Un curso guarda sus tres datos y se aprueba a partir de 70.
import sys

# Una lectura por palabra admite tanto espacios como saltos de línea.
palabras = (palabra for linea in sys.stdin for palabra in linea.split())

from dataclasses import dataclass


@dataclass
class Curso:
    nombre: str
    creditos: int
    nota: float


nombre = input("Curso: ")
print("Creditos: ", end="", flush=True)
creditos = int(next(palabras))
print("Nota: ", end="", flush=True)
nota = float(next(palabras))
curso = Curso(nombre, creditos, nota)
print(f"{curso.nombre} | Creditos: {curso.creditos} | Nota: {curso.nota:.6g}")
print("Aprobado" if curso.nota >= 70 else "Reprobado")
