# Sigue los datos desde el mensaje «INTRODUZCA LOS SIGUIENTES DATOS» hasta «El area del triangulo es».
import sys


def main():
    baseNumero = 0.0
    altura = 0.0
    areaTriangulo = 0.0

    print("INTRODUZCA LOS SIGUIENTES DATOS\n")
    print("Base  : ", end="", flush=True)
    baseNumero = float(leer_palabra())
    print("Altura: ", end="", flush=True)
    altura = float(leer_palabra())

    areaTriangulo = (baseNumero * altura) / 2

    print(f"\n\nEl area del triangulo es: {areaTriangulo:.6g}")

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
