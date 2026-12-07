# Sucesion de Fibonacci
import sys


def main():
    terminoBuscado = 0
    cantidad = 0

    print("Ingrese el termino de Fibonacci: ", end="", flush=True)
    terminoBuscado = int(leer_palabra())

    # Validar que el termino sea positivo
    while terminoBuscado <= 0:
        print("El termino debe ser mayor que cero: ", end="", flush=True)
        terminoBuscado = int(leer_palabra())

    # Llamar la funcion y guardar el resultado
    cantidad = fibonacci(terminoBuscado)
    print(f"Cantidad: {cantidad}")

    return 0


def fibonacci(n):
    anterior = 0
    actual = 1
    siguiente = 0

    if n == 1:
        return anterior

    if n == 2:
        return actual

    for i in range(3, n + 1):
        siguiente = anterior + actual
        anterior = actual
        actual = siguiente

    return actual


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
