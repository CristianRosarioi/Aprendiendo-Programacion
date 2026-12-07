# Sigue los datos desde el mensaje «Entre un numero >= cero» hasta «El factorial de».
import sys


def main():
    numero = 0
    factorial = 1

    while True:
        print("Entre un numero >= cero: ", end="", flush=True)
        numero = int(leer_palabra())

        if not (numero < 0):
            break

    for cnt in range(1, numero + 1):
        factorial *= cnt

    print(f"El factorial de {numero} es: {factorial}")

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
