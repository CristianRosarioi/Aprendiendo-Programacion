# Sigue los datos desde el mensaje «Entre un numero» hasta «El factorial de».
import sys


def main():
    numero = 0
    factorial = 1

    print("Entre un numero: ", end="", flush=True)
    numero = int(leer_palabra())

    for cnt in range(1, numero + 1):
        factorial *= cnt

    print(f"El factorial de {numero} es: {factorial}")

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
