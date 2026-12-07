# Sigue los datos desde el mensaje «Entre numeros, <CTRL>+Z dos veces termina» hasta «DESPUES DE pop_back».
import sys


def main():
    vect1 = []
    num = 0.0

    print("\n\nEntre numeros, <CTRL>+Z dos veces termina\n")

    while True:
        datoValido1 = True

        try:
            num = float(leer_palabra())
        except (ValueError, EOFError, StopIteration):
            datoValido1 = False

        if not datoValido1:
            break

        vect1.append(num)

    print(
        f"\n\nDEL VECTOR vect1:\n\ncapacity() es: {"no expuesta por list"}\n    size() es: {len(vect1)}\nmax_size() es: {"depende de la memoria disponible"}\n    back() es: {vect1[-1]:.6g}")
    vect1.pop()
    print(
        f"\n\nDESPUES DE pop_back:\n\ncapacity() es: {"no expuesta por list"}\n    size() es: {len(vect1)}\nmax_size() es: {"depende de la memoria disponible"}\n    back() es: {vect1[-1]:.6g}\n")

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
