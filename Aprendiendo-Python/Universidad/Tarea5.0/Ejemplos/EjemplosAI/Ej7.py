# Sigue calcularPromedio en el programa y observa la salida «Introduzca la nota».
import sys


def main():
    notas = [0.0] * 5
    promedio = 0.0

    for i in range(0, len(notas)):
        print(f"Introduzca la nota {i + 1}: ", end="", flush=True)
        notas[i] = float(leer_palabra())

    promedio = calcularPromedio(notas)
    print(f"El promedio es: {promedio:.6g}")

    return 0


def calcularPromedio(notas):
    suma = 0

    for i in range(0, len(notas)):
        suma += notas[i]

    return suma / len(notas)


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
