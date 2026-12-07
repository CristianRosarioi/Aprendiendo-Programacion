# Sigue los datos desde el mensaje «Entre un numero positivo» hasta «Numero introducido».
import sys


def main():
    numero = 0

    while True:
        print("Entre un numero positivo: ", end="", flush=True)
        numero = int(leer_palabra())

        if numero <= 0:
            print("\nNumero invalido.  Intentelo de nuevo.\n\n", end="", flush=True)

        if not (numero <= 0):
            break

    print(f"Numero introducido: {numero}")

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
