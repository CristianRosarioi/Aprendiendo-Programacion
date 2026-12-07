# Enunciado: Leer edad, nombre completo y sexo F/M; elegir y contar vocal. Mujer adulta: i; mujer menor: a; hombre adulto: e; hombre menor: o. Conceptos: cin.ignore, getline, if anidados, for, tolower y contador.
import sys


def main():
    edad = 0

    # Decide si se utiliza la vocal para mayor o menor de edad.
    nombre = ""

    # Guarda nombre y apellido, incluidos los espacios.
    sexo = ""

    # F o M; se permiten también f y m.
    vocal = ' '

    # Se reemplaza al determinar sexo y edad.
    cantidad = 0

    # Ninguna coincidencia antes del recorrido.
    print("Edad: ", end="", flush=True)
    edad = int(leer_palabra())
    leer_caracter()

    # Descarta ENTER antes de leer la línea completa.
    print("Nombre completo: ", end="", flush=True)
    nombre = leer_linea_consola()
    print("Sexo (F/M): ", end="", flush=True)
    sexo = leer_letra()

    # Condiciones anidadas: primero sexo, luego edad dentro de cada caso.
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
        print("Sexo invalido: escriba F o M.")

        return 0

        # Sin vocal elegida no se debe contar.
    longitud = int(len(nombre))

    # Nombre de tamaño habitual.
    for i in range(0, longitud):
        # at(i) recorre desde 0 hasta longitud-1; incluye los espacios.
        # Convertir cada byte antes de tolower evita un argumento negativo.
        letra = ord(nombre[i].lower())

        if letra == ord(vocal):
            # == compara; = asigna un nuevo valor.
            cantidad += 1

            # ++ agrega una coincidencia.
    print(f"La vocal '{vocal}' aparece {cantidad} veces en el nombre.")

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
