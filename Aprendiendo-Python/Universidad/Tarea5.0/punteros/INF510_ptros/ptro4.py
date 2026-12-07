# Incrementa un carácter, un entero y un real. El tipo, y no su tamaño, distingue los tres casos: int y float pueden ocupar los mismos bytes.
import sys

# Una lectura por palabra admite tanto espacios como saltos de línea.
palabras = (palabra for linea in sys.stdin for palabra in linea.split())

# En los lenguajes administrados se distingue el tipo, no su tamaño en bytes.
print("\nEntre un char : ", end="", flush=True)
letra = next(palabras)
print("\nEntre un int : ", end="", flush=True)
entero = int(next(palabras))
print("\nEntre un real : ", end="", flush=True)
real = float(next(palabras))
letra = chr(ord(letra[0]) + 1)

entero += 1
real += 1

print(f"\n{letra}, {entero}, {real:.6g}")
