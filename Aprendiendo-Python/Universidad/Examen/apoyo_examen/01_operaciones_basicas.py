# Enunciado: Leer dos enteros y mostrar suma, resta, producto, cocientes y residuo. Conceptos: int, double, operadores + - * / %, cin, cout, if y división.
import sys


def main():
    primero = 0

    # Primer operando, leído antes de hacer las cuentas.
    segundo = 0

    # Segundo operando; también será el divisor.
    print("Primer entero: ", end="", flush=True)
    primero = int(leer_palabra())
    print("Segundo entero: ", end="", flush=True)
    segundo = int(leer_palabra())
    print(f"Suma: {primero + segundo}")
    print(f"Resta: {primero - segundo}")
    print(f"Producto: {primero * segundo}")

    # == pregunta igualdad; = asignaría un valor. El cero no puede dividir.
    if segundo != 0:
        print(f"Division entera: {int(primero / segundo)}")

        # Convertir ANTES de / produce un cociente double con decimales.
        cocienteDecimal = float(primero) / segundo
        print(f"Division decimal: {cocienteDecimal:.6g}")

        # % calcula lo que sobra al dividir enteros: 10 % 3 vale 1.
        print(f"Residuo: {residuo(primero, segundo)}")
    else:
        print("No se puede dividir ni obtener residuo entre cero.")

    # / con dos int trunca la parte decimal: 10 / 3 da 3.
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
