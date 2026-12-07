# Calculadora con argumentos de linea de comandos
import sys


def main():
    numero1 = 0.0
    numero2 = 0.0
    resultado = 0.0
    operacion = ""

    # Verificar cantidad de argumentos
    if len(sys.argv) != 4:
        print("Uso: calculadora numero1 operacion numero2")

        return 1

    # Convertir los argumentos a numeros
    numero1 = float(sys.argv[1])

    operacion = sys.argv[2][0]

    numero2 = float(sys.argv[3])

    # Seleccionar la operacion
    if operacion == '+':
        resultado = sumar(numero1, numero2)
    elif operacion == '-':
        resultado = restar(numero1, numero2)
    elif operacion == '*':
        resultado = multiplicar(numero1, numero2)
    elif operacion == '/':
        if numero2 == 0:
            print("Error: division entre cero.")

            return 1

        resultado = dividir(numero1, numero2)
    else:
        print("Operacion no valida.")

        return 1

    print(f"Resultado: {resultado:.6g}")

    return 0


def sumar(a, b):
    return a + b


def restar(a, b):
    return a - b


def multiplicar(a, b):
    return a * b


def dividir(a, b):
    return a / b


if __name__ == "__main__":
    raise SystemExit(main())
