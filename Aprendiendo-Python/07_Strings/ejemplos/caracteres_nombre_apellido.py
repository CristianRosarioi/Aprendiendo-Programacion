# Distingue la captura de una palabra de la lectura de una línea completa.
import sys

# Una lectura por palabra admite tanto espacios como saltos de línea.
palabras = (palabra for linea in sys.stdin for palabra in linea.split())

print("INTRODUZCA LOS SIGUIENTES DATOS\n")
print("Nombre  : ", end="", flush=True)
nombre = next(palabras)
print("Apellido: ", end="", flush=True)
apellido = next(palabras)
print(f"\n\nSu nombre completo es: {nombre} {apellido}")
