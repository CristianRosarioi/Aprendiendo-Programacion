# Programa independiente: añade una cuenta ficticia con el perfil elegido.
import sys


def main():
    Usuario = ""
    Clave = ""
    Perfil = ""
    opcion = 0

    print("\nIntroduzca su Usuario: ", end="", flush=True)
    Usuario = leer_linea_consola()
    print("Introduzca su Clave: ", end="", flush=True)
    Clave = leer_linea_consola()
    print("\nSeleccione el perfil del usuario:")
    print("1. Dueno")
    print("2. Vendedor")
    print("Opcion: ", end="", flush=True)
    opcion = int(leer_palabra())

    while (opcion < 1) or (opcion > 2):
        print("Opcion invalida. Introduzca 1 o 2: ", end="", flush=True)
        opcion = int(leer_palabra())

    if opcion == 1:
        Perfil = "Dueno"
    else:
        Perfil = "Vendedor"

    guardarUsuario(Usuario, Clave, Perfil)

    return 0


def guardarUsuario(Usuario, Clave, Perfil):
    archivo = abrir_a("usuarios.txt")

    if archivo is None:
        print("Error al abrir el archivo usuarios.txt")

        return

    archivo.write(f"{Usuario}\n")
    archivo.write(f"{Clave}\n")
    archivo.write(f"{Perfil}\n\n")

    if archivo is not None:
        archivo.close()

    print("\nUsuario y perfil guardados en usuarios.txt")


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


def descartar_linea():
    leer_linea_consola()


def abrir_a(nombre):
    try:
        return open(nombre, "a", encoding="utf-8")
    except OSError:
        return None


if __name__ == "__main__":
    raise SystemExit(main())
