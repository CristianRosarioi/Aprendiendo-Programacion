# Elige entre dos textos con una expresión condicional.
import sys

# Una lectura por palabra admite tanto espacios como saltos de línea.
palabras = (palabra for linea in sys.stdin for palabra in linea.split())

print("Nota: ", end="", flush=True)
nota = float(next(palabras))

estado = "Aprobado" if nota >= 60 else "Reprobado"

print(f"Estado: {estado}")
