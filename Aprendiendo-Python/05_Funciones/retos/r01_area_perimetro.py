# Aplica dos funciones distintas a las mismas dimensiones.
import sys

# Una lectura por palabra admite tanto espacios como saltos de línea.
palabras = (palabra for linea in sys.stdin for palabra in linea.split())


def area(ancho, alto):
    return ancho * alto


def perimetro(ancho, alto):
    return 2 * (ancho + alto)


print("Ancho: ", end="", flush=True)
ancho = float(next(palabras))
print("Alto: ", end="", flush=True)
alto = float(next(palabras))
print(f"Area: {area(ancho, alto):.6g}")
print(f"Perimetro: {perimetro(ancho, alto):.6g}")
