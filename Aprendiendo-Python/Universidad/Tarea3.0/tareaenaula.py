# Sigue los datos desde el mensaje «Cuantos anos tienes?» hasta «Sabias que tu nombre tiene».
import sys

edad = 0
nombre = ""
sexo = ""
vocal = ""
letra = ""
i = 0
cantidad = 0


def main():
    global cantidad, edad, i, letra, sexo, vocal
    print("Cuantos anos tienes? ", end="", flush=True)
    edad = int(leer_palabra())
    leer_caracter()
    print("Cual es tu nombre completo? ", end="", flush=True)
    nombre = leer_linea_consola()
    print("Cual es tu sexo? [F o M] ", end="", flush=True)
    sexo = leer_letra()

    if (sexo == 'F') or (sexo == 'f'):
        if edad >= 18:
            vocal = 'i'
        else:
            vocal = 'a'
    elif (sexo == 'M') or (sexo == 'm'):
        if edad >= 18:
            vocal = 'e'
        else:
            vocal = 'o'
    else:
        print("Sexo no valido. Escriba F o M.")

        return 0

    i = 0

    while i < len(nombre):
        letra = nombre[i]

        if letra.lower() == vocal:
            cantidad += 1

        i += 1

    print(f"Sabias que tu nombre tiene {cantidad} letras '{vocal}'?")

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
