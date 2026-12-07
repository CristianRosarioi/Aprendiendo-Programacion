# Una función recibe los operandos y devuelve el resultado al programa principal.
import sys

# Una lectura por palabra admite tanto espacios como saltos de línea.
palabras = (palabra for linea in sys.stdin for palabra in linea.split())


def sumar(a, b):
    return a + b


print("Ingresa dos numeros: ", end="", flush=True)
a = int(next(palabras))
b = int(next(palabras))
print(f"{a} + {b} = {sumar(a, b)}")
