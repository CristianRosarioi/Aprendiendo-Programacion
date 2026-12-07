# Una función recibe los operandos y devuelve el resultado al programa principal.
import sys

# Una lectura por palabra admite tanto espacios como saltos de línea.
palabras = (palabra for linea in sys.stdin for palabra in linea.split())


def promedio(a, b, c):
    return (a + b + c) / 3.0


print("Ingresa 3 notas: ", end="", flush=True)
a = float(next(palabras))
b = float(next(palabras))
c = float(next(palabras))
print(f"Promedio: {promedio(a, b, c):.6g}")
