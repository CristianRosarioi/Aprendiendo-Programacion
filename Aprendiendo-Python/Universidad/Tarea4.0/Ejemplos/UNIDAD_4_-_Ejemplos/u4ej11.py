# Sigue los datos desde el mensaje «Entre un numero» hasta «El vector tiene».
import sys


def main():
    numeros = []
    num = 0

    print("Entre un numero: ", end="", flush=True)
    num = int(leer_palabra())
    numeros.append(num)
    print(f"El vector tiene {len(numeros)} elementos.")

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
