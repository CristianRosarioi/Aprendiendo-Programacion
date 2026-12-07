# Sigue los datos desde el mensaje «Ingrese el primer numero» hasta «El promedio es».
import sys


def main():
    num1 = 0.0
    num2 = 0.0
    num3 = 0.0
    promedio = 0.0

    print("Ingrese el primer numero: ", end="", flush=True)
    num1 = float(leer_palabra())
    print("Ingrese el segundo numero: ", end="", flush=True)
    num2 = float(leer_palabra())
    print("Ingrese el tercer numero: ", end="", flush=True)
    num3 = float(leer_palabra())

    promedio = (num1 + num2 + num3) / 3

    print(f"El promedio es: {promedio:.6g}")

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
