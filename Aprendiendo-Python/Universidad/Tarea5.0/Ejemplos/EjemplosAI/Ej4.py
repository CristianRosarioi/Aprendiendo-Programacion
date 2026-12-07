# Sigue calcularPromedio en el programa y observa la salida «Introduzca la primera nota».
import sys


def calcularPromedio(n1, n2, n3):
    promedio = 0.0
    promedio = (n1 + n2 + n3) / 3.0

    return promedio


def main():
    nota1 = 0.0
    nota2 = 0.0
    nota3 = 0.0
    promedioFinal = 0.0

    print("Introduzca la primera nota: ", end="", flush=True)
    nota1 = float(leer_palabra())
    print("Introduzca la segunda nota: ", end="", flush=True)
    nota2 = float(leer_palabra())
    print("Introduzca la tercera nota: ", end="", flush=True)
    nota3 = float(leer_palabra())
    promedioFinal = calcularPromedio(nota1, nota2, nota3)
    print(f"Promedio final: {promedioFinal:.2f}")

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
