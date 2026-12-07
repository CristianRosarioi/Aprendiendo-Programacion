# Sigue los datos desde el mensaje «Entre un caracter a buscar».
import sys


def main():
    msj = "Vive como si fueras a morir manana, "
    msj += "aprende como si fueras a vivir para siempre."
    letra = ""
    posicion = 0
    cnt = 0

    print("Entre un caracter a buscar: ", end="", flush=True)
    letra = leer_letra()
    posicion = msj.find(letra)

    while (posicion != -1) and (posicion + 1 < len(msj)):
        cnt += 1

        posicion = msj.find(letra, posicion + 1)

    print(f"Hay {cnt} {letra} en la cadena.\n", end="", flush=True)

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
