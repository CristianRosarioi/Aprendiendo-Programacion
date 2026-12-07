# Sigue los datos desde el mensaje «Entre un numero» hasta «El numero es».
import sys


def main():
    numero = 0
    mensaje = ""

    print("Entre un numero: ", end="", flush=True)
    numero = int(leer_palabra())

    mensaje = ("Positivo" if (numero > 0) else "Negativo o Cero")

    print(f"El numero es {mensaje}")

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
