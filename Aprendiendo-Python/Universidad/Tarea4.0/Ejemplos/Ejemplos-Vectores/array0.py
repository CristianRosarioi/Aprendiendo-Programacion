# Sigue los datos desde el mensaje «> Entre numeros reales, CTRL+Z termina» hasta «La suma de los reales suplidos es».
import sys


def main():
    a = [0.0] * 10000

    # Declara un array de size fijo de 10000 doubles
    indice = 0

    print("\n\n => Entre numeros reales, CTRL+Z termina\n")

    while True:
        datoValido1 = True

        try:
            a[indice] = float(leer_palabra())
        except (ValueError, EOFError, StopIteration):
            datoValido1 = False

        if not datoValido1:
            break

        indice += 1

    suma = 0

    for i in range(0, indice):
        suma = suma + a[i]

        # Acumula los valores a[i]
    print(f"La suma de los reales suplidos es: {suma:.6g}")

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
