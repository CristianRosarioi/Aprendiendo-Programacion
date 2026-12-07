# Enunciado: Leer dos enteros y hacer operaciones basicas.
import sys


def main():
    primero = 0
    segundo = 0

    # Operandos leidos por teclado.
    print("Dos enteros: ", end="", flush=True)
    primero = int(leer_palabra())
    segundo = int(leer_palabra())
    print(f"Suma: {primero + segundo}")
    print(f"Resta: {primero - segundo}")
    print(f"Producto: {primero * segundo}")

    # == compara; = asigna. Evitamos / y % cuando el divisor es cero.
    if segundo == 0:
        print("No se puede dividir entre cero.")
    else:
        print(f"Division entera: {int(primero / segundo)}")
        print(f"Division decimal: {float(primero) / segundo:.6g}")
        print(f"Residuo: {residuo(primero, segundo)}")

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())


def residuo(a, b):
    # En C++ el signo del residuo es el del dividendo.
    resto = abs(a) % abs(b)

    return -resto if a < 0 else resto


if __name__ == "__main__":
    raise SystemExit(main())
