# Enunciado: Elegir vocal por edad y sexo F/M; contarla en nombre completo.
import sys


def main():
    edad = 0

    # La mayoria de edad comienza a los 18.
    nombre = ""

    # Puede incluir espacios.
    sexo = ""
    vocal = ' '

    # La vocal se elige tras validar F/M.
    cantidad = 0

    # Contador sin coincidencias inicialmente.
    print("Edad: ", end="", flush=True)
    edad = int(leer_palabra())
    leer_caracter()

    # Descarta ENTER si la edad se escribio sola en su linea.
    print("Nombre completo: ", end="", flush=True)
    nombre = leer_linea_consola()
    print("Sexo F/M: ", end="", flush=True)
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
        print("Sexo invalido.")

        return 0

    # Indices 0..size()-1; en UTF-8 esto recorre bytes, no letras completas.
    longitud = int(len(nombre))

    for i in range(0, longitud):
        # cctype requiere byte valido: convertir ANTES de tolower.
        letra = ord(nombre[i].lower())

        if letra == ord(vocal):
            cantidad += 1

        # == compara; = asigna.
    print(f"Vocal {vocal}: {cantidad}")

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
