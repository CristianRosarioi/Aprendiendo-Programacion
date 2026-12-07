# Sigue los datos desde el mensaje «INICIO DE CAPTURA DE DATOS» hasta «Su nombre».
import sys


def main():
    TAMANO = 20
    nombre = ""
    edad = 0

    print("INICIO DE CAPTURA DE DATOS\n")
    print("Edad  : ", end="", flush=True)
    edad = int(leer_palabra())
    leer_caracter()

    # ver aqui uso de cin.ignore
    print("Nombre: ", end="", flush=True)
    nombre = leer_linea_consola()[:TAMANO - 1]
    print(f"\n\nSu nombre : {nombre}\n\nSu edad es: {edad}")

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
