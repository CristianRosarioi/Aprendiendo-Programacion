# Escriba un programa que lea dos números: double base y int exponente. El programa debe calcular la potencia de base elevado a exponente, considere además que el exponente puede ser negativo. Si exponente < 0; entonces potencia = 1 / base elevado al exponente positivo. La idea es no usar la función pow de la librería <cmath>, el objetivo es escribir un algoritmo que calcule la potencia.
import sys


def main():
    baseNumero = 0.0
    exponente = 0

    print("Ingrese la base: ", end="", flush=True)
    baseNumero = float(leer_palabra())
    print("Ingrese el exponente: ", end="", flush=True)
    exponente = int(leer_palabra())

    if (baseNumero == 0) and (exponente < 0):
        print("No se puede dividir entre cero.")

        return 0

    potencia = 1
    repeticiones = exponente

    if repeticiones < 0:
        repeticiones = -repeticiones

    for i in range(0, repeticiones):
        potencia *= baseNumero

    if exponente < 0:
        potencia = 1 / potencia

    print(f"Resultado: {potencia:.6g}")

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
