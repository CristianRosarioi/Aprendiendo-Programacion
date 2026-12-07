# Sigue validaOperador, opera en el programa y observa la salida «Operador incorrecto!».
import sys

SUMA = 1
RESTA = 2
MULTIPLICA = 3
DIVIDE = 4
ERROR = 99


def main():
    CANT_ARGUMENTOS = 4
    numA = 0.0
    numB = 0.0
    operadorStr = ""
    operador = 0

    if len(sys.argv) == CANT_ARGUMENTOS:
        operadorStr = sys.argv[2]

        operador = validaOperador(operadorStr)

        if operador != ERROR:
            numA = float(sys.argv[1])

            # convierte a numero de punto flotante, atoi a entero
            numB = float(sys.argv[3])

            # convierte a numero de punto flotante, atoi a entero
            print(f"{opera(numA, numB, operador):.6g}")
        else:
            print("Operador incorrecto!\n\nUso: u5ej02 <numero> + <numero>")
    else:
        print("Numero incorrecto de argumentos!\n\nUso: u5ej02 <numero> + <numero>")

    return 0


def validaOperador(operador):
    op = operador[0]
    resultado = 99

    if op == '+':
        resultado = SUMA
    elif op == '-':
        resultado = RESTA
    elif op == 'x' or op == 'X':
        resultado = MULTIPLICA
    elif op == '/':
        resultado = DIVIDE
    else:
        resultado = ERROR

    return resultado


def opera(a, b, operador):
    resultado = 0

    if operador == SUMA:
        resultado = a + b
    elif operador == RESTA:
        resultado = a - b
    elif operador == MULTIPLICA:
        resultado = a * b
    elif operador == DIVIDE:
        resultado = a / b

    return resultado


if __name__ == "__main__":
    raise SystemExit(main())
