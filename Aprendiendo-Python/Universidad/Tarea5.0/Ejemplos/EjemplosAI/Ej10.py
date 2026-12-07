# Sigue mostrarMenu, sumar, restar, multiplicar, dividir en el programa y observa la salida «Seleccione una opcio».
import sys


def main():
    opcion = 0
    numero1 = 0.0
    numero2 = 0.0
    resultado = 0.0

    while True:
        mostrarMenu()
        print("Seleccione una opcion: ", end="", flush=True)
        opcion = int(leer_palabra())

        while (opcion < 0) or (opcion > 4):
            print("Opcion invalida: ", end="", flush=True)
            opcion = int(leer_palabra())

        if opcion != 0:
            print("Introduzca el primer numero: ", end="", flush=True)
            numero1 = float(leer_palabra())
            print("Introduzca el segundo numero: ", end="", flush=True)
            numero2 = float(leer_palabra())

            if opcion == 1:
                resultado = sumar(numero1, numero2)
            elif opcion == 2:
                resultado = restar(numero1, numero2)
            elif opcion == 3:
                resultado = multiplicar(numero1, numero2)
            elif opcion == 4:
                while numero2 == 0:
                    print("No se puede dividir entre cero.")
                    print("Introduzca otro divisor: ", end="", flush=True)
                    numero2 = float(leer_palabra())

                resultado = dividir(numero1, numero2)

            print(f"Resultado: {resultado:.6g}")

        if opcion == 0:
            break

    print("Programa finalizado.")

    return 0


def mostrarMenu():
    print("\nCALCULADORA")
    print("1. Sumar")
    print("2. Restar")
    print("3. Multiplicar")
    print("4. Dividir")
    print("0. Salir")


def sumar(a, b):
    return a + b


def restar(a, b):
    return a - b


def multiplicar(a, b):
    return a * b


def dividir(a, b):
    return a / b


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
