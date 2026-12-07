# Convierte Celsius a Fahrenheit sin truncar los decimales.
import sys

# Una lectura por palabra admite tanto espacios como saltos de línea.
palabras = (palabra for linea in sys.stdin for palabra in linea.split())

print("Grados Celsius: ", end="", flush=True)
celsius = float(next(palabras))

fahrenheit = celsius * 9 / 5 + 32

print(f"Fahrenheit: {fahrenheit:.6g}")
