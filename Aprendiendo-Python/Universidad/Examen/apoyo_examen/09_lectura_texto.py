# Enunciado: Leer edad y nombre completo, mostrar longitud y primer carácter. Conceptos: string, getline, cin.ignore, size, at e índices desde cero.
import sys


def main():
    edad = 0

    # Lectura previa para estudiar cómo se combina cin con getline.
    nombre = ""

    # Almacena la línea completa, incluidos los espacios.
    print("Edad: ", end="", flush=True)
    edad = int(leer_palabra())

    # cin >> deja el ENTER en la entrada; ignore() consume un carácter.
    # Se supone que después de la edad viene directamente ENTER.
    leer_caracter()
    print("Nombre completo: ", end="", flush=True)
    nombre = leer_linea_consola()

    # cin >> nombre solo leería hasta el primer espacio.
    print(f"Edad: {edad}, longitud: {len(nombre)}")

    # at(0) obtiene el primer carácter; una cadena vacía no tiene índice 0.
    if not (len(nombre) == 0):
        print(f"Primer caracter: {nombre[0]}")
    else:
        print("El nombre esta vacio; no tiene primer caracter.")

    # size() mide unidades de almacenamiento (bytes en UTF-8), no letras Unicode.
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
