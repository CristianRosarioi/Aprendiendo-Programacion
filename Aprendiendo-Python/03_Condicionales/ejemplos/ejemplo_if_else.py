# Evalúa primero el intervalo válido y después los umbrales de la nota.
import sys

# Una lectura por palabra admite tanto espacios como saltos de línea.
palabras = (palabra for linea in sys.stdin for palabra in linea.split())

print("Ingresa tu nota (0-100): ", end="", flush=True)
nota = float(next(palabras))

if not 0 <= nota <= 100:
    print("Error: nota invalida")
elif nota >= 90:
    print("Excelente (A)")
elif nota >= 70:
    print("Aprobado (C)")
else:
    print("Reprobado (F)")
