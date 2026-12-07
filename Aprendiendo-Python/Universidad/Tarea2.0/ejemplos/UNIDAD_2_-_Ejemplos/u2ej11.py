# Sigue los datos desde el mensaje «Desea continuar» hasta «Fin del programa».
import sys


def main():
    seguir = ""

    while True:
        print("Desea continuar: ", end="", flush=True)
        seguir = leer_letra()

        if not ((seguir == 's') or (seguir == 'S')):
            break

    print("Fin del programa.")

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


if __name__ == "__main__":
    raise SystemExit(main())
