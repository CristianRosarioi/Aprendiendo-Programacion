# Este programa demuestra el uso de la funcion tellg
import sys


def main():
    offset = 0

    # Almacena la posicion a la que nos moveremos
    numBytes = 0

    # Almacena el tamanao del archivo
    ch = ""

    # Almacena un caracter
    again = ""

    # Almacena S o N
    # Abrir el archivo de solo lectura
    file = None

    file = abrir_binario("letters.txt", "r")

    # Determinar el numero de bytes en el archivo
    file.seek(0, 2)
    numBytes = file.tell()
    print(f"El archivo tiene {numBytes} bytes.\n", end="", flush=True)

    # Volvemos al inicio del archivo
    file.seek(0, 0)

    # Permitir al usuario que se mueva libremente en el archivo
    while True:
        # Muestra la posicion actual
        print(f"Posicion actual: {file.tell()}")

        # Pide el numero de byte al usuario
        print("Entre la posicion (offset) a la que quiere moverse desde el inicio: ",
              end="", flush=True)
        offset = int(leer_palabra())

        # Nos movemos a la posicion especificada por el usuario
        # y desplegamos el caracter que hay en ella
        if offset >= numBytes:
            print("No puede leer una posicion luego del fin del archivo.\n",
                  end="", flush=True)
        else:
            file.seek(offset, 0)
            byteLeido1 = file.read(1)

            if byteLeido1:
                ch = byteLeido1.decode("latin-1")

            print(f"Caracter leido: {ch}")

        print("Leer otro caracter (S/N)? ", end="", flush=True)
        again = leer_letra()

        if not ((again == 'S') or (again == 's')):
            break

    # (toupper(again) == 'S')
    # Cerrar el archivo
    if file is not None:
        file.close()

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


def abrir_binario(nombre, modo):
    try:
        return open(nombre, modo + "b")
    except OSError:
        return None


if __name__ == "__main__":
    raise SystemExit(main())
