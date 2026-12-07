# Cada función realiza una sola operación.
import sys

# Una lectura por palabra admite tanto espacios como saltos de línea.
palabras = (palabra for linea in sys.stdin for palabra in linea.split())


def sumar(a, b):
    return a + b


def restar(a, b):
    return a - b


def multiplicar(a, b):
    return a * b


def dividir(a, b):
    return a / b


print("Primer numero: ", end="", flush=True)
x = int(next(palabras))
print("Segundo numero: ", end="", flush=True)
y = int(next(palabras))
print(f"Suma: {sumar(x, y)}")
print(f"Resta: {restar(x, y)}")
print(f"Producto: {multiplicar(x, y)}")

if y != 0:
    print(f"Division: {dividir(x, y):.6g}")
else:
    print("Division no definida")
