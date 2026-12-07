# Enunciado: Leer un texto y un carácter; contar cuántas veces aparece. Conceptos: char frente a string, getline, for, at, comparación ==.
import sys


def main():
    texto = ""

    # Secuencia completa de caracteres a recorrer.
    buscado = ""

    # Un solo carácter leído con cin >>; omite espacios.
    apariciones = 0

    # Ninguna coincidencia antes de recorrer.
    print("Texto: ", end="", flush=True)
    texto = leer_linea_consola()
    print("Caracter a buscar (sin espacios): ", end="", flush=True)
    buscado = leer_letra()
    longitud = int(len(texto))

    # Textos de tamaño habitual.
    for i in range(0, longitud):
        # Índices desde cero: el ciclo termina antes de i == longitud.
        if texto[i] == buscado:
            # == pregunta; = cambiaría el dato.
            apariciones += 1

            # ++ suma una aparición al contador.
    print(f"Apariciones de '{buscado}': {apariciones}")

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


def leer_linea_consola():
    inicial = leer_caracter()

    if inicial in ("", "\n"):
        return ""

    return inicial + sys.stdin.readline().rstrip("\n")


if __name__ == "__main__":
    raise SystemExit(main())
