# Enunciado: Contar apariciones de un caracter en una cadena.
import sys


def main():
    texto = ""

    # Texto completo que se examina.
    print("Texto (puede incluir espacios): ", end="", flush=True)
    texto = leer_linea_consola()

    buscado = ""

    # Se lee al ejecutar; cin >> omite blancos.
    print("Caracter a buscar (sin espacios): ", end="", flush=True)
    buscado = leer_letra()

    apariciones = 0

    # Empieza sin coincidencias.
    # Textos habituales: size() devuelve bytes y cabe en int.
    longitud = int(len(texto))

    for i in range(0, longitud):
        # Indices: 0..longitud-1.
        if texto[i] == buscado:
            apariciones += 1

        # == compara.
    print(f"Apariciones: {apariciones}")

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
