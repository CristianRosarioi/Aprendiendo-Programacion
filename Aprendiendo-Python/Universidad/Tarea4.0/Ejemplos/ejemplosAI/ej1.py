# Sigue los datos desde el mensaje «Ingrese la nota» hasta «Promedio».
import sys


def main():
    TAMANO = 4
    notas = [0.0] * TAMANO
    suma = 0
    i = 0
    i = 0

    while i < TAMANO:
        print(f"Ingrese la nota {i + 1}: ", end="", flush=True)
        notas[i] = float(leer_palabra())

        i += 1

    print("\nNotas ingresadas:")

    i = 0

    while i < TAMANO:
        print(f"{notas[i]:.6g}")

        suma += notas[i]
        i += 1

    print(f"Promedio: {suma / TAMANO:.6g}")

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
