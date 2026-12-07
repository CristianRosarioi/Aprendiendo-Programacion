# Escribir un programa que le solicite al usuario introducir su nombre (utilice una variable tipo char -arreglo de char [30]- para almacenar el valor) y la edad (puede almacenarla en una variable tipo int) e imprima “Hola nombre, usted tiene XX años”, donde nombre representa el dato leído por teclado y XX la edad. Considere que la persona puede tener dos nombres (ver cin.getline() y cin.ignore()).
import sys


def main():
    nombre = ""
    edad = 0

    print("Ingrese su nombre: ", end="", flush=True)
    nombre = leer_linea_consola()[:30 - 1]

    # Leer el nombre completo, incluyendo espacios
    print("Ingrese su edad: ", end="", flush=True)
    edad = int(leer_palabra())
    print(f"Hola {nombre}, usted tiene {edad} años.")

    return 0


# Conserva el separador de la última palabra para los ejemplos que luego leen una línea.
pendiente = ""


def leer_caracter():
    global pendiente

    if pendiente:
        caracter, pendiente = pendiente, ""

        return caracter

    return sys.stdin.read(1)


def leer_letra():
    caracter = leer_caracter()

    while caracter and caracter.isspace():
        caracter = leer_caracter()

    if not caracter:
        raise EOFError("Se esperaba otro dato")

    return caracter


def leer_palabra():
    global pendiente
    palabra = leer_letra()
    caracter = leer_caracter()

    while caracter and not caracter.isspace():
        palabra += caracter

        caracter = leer_caracter()

    pendiente = caracter

    return palabra


def leer_linea_consola():
    inicial = leer_caracter()

    if inicial in ("", "\n"):
        return ""

    return inicial + sys.stdin.readline().rstrip("\n")


if __name__ == "__main__":
    raise SystemExit(main())
