# Sigue mostrarArchivo en el programa y observa la salida «Introduzca el nombre del archivo».
import sys


def main():
    nombreArchivo = ""

    # Solicitar el nombre del archivo
    print("Introduzca el nombre del archivo: ", end="", flush=True)
    nombreArchivo = leer_linea_consola()

    # Llamar a la funcion que muestra el archivo
    mostrarArchivo(nombreArchivo)

    return 0


def mostrarArchivo(nombreArchivo):
    # Abrir el archivo en modo lectura
    archivo = abrir_r(nombreArchivo)

    # Verificar que el archivo se haya abierto
    if archivo is None:
        print("No se pudo abrir el archivo.")

        return

    linea = ""
    numeroLinea = 1
    lineasPantalla = 0

    # Leer todas las lineas del archivo
    while True:
        lineaLeida1 = leer_linea(archivo)

        if lineaLeida1 is not None:
            linea = lineaLeida1

        if lineaLeida1 is None:
            break

        # Hacer una pausa cada 24 lineas
        if lineasPantalla == 24:
            print("\nPresione Enter para continuar...", end="", flush=True)
            leer_caracter()

            lineasPantalla = 0

        # Mostrar el numero y contenido de la linea
        print(f"{numeroLinea}: {linea}")

        # Aumentar los contadores
        numeroLinea += 1
        lineasPantalla += 1

    # Cerrar el archivo
    if archivo is not None:
        archivo.close()


# Conserva el separador de la última palabra para los ejemplos que luego leen una línea.
pendiente = ""


def leer_caracter():
    global pendiente

    if pendiente:
        caracter, pendiente = pendiente, ""

        return caracter

    return sys.stdin.read(1)


def leer_linea_consola():
    inicial = leer_caracter()

    if inicial in ("", "\n"):
        return ""

    return inicial + sys.stdin.readline().rstrip("\n")


def leer_linea(archivo):
    linea = archivo.readline() if archivo is not None else ""

    return linea.rstrip("\n") if linea else None


def abrir_r(nombre):
    try:
        return open(nombre, "r", encoding="utf-8")
    except OSError:
        return None


if __name__ == "__main__":
    raise SystemExit(main())
