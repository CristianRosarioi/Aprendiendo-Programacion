# Sigue los datos desde el mensaje «ingrese el prime numero» hasta «el residuo es».
import sys


def main():
    num1 = 0
    num2 = 0

    print("ingrese el prime numero: ", end="", flush=True)
    num1 = int(leer_palabra())
    print("ingrese el sefundo numero: ", end="", flush=True)
    num2 = int(leer_palabra())
    print(f"la suma es: {num1 + num2}")
    print(f"la resta es:{num1 - num2}")
    print(f"la multiplicacion es:{num1 * num2}")
    print(f"la division es:{int(num1 / num2)}")
    print(f"el residuo es:{residuo(num1, num2)}")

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
