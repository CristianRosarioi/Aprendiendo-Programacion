# Crea un archivo de registros si el nombre está disponible; un archivo anterior se conserva.
import sys

matricula = ""
nombre = ""
apellido = ""
indice = ""


def main():
    NombreDeArchivo = ""

    # Para capturar el nombre del archivo
    print("\n CREACION DE ARCHIVO DE TEXTO")
    print("\n  Entre el nombre del archivo:  ", end="", flush=True)
    NombreDeArchivo = leer_palabra()
    Escritura = crear_archivo(NombreDeArchivo)

    if Escritura is None:
        print("\n ERROR! NO SE PUDO ABRIR EL ARCHIVO, SE ABORTA EL PROCESO\n\nPulse ENTER para continuar ", end="", flush=True)

        raise SystemExit(0)
    else:
        print("\nEL ARCHIVO SE ABRIO EXITOSAMENTE\nSE PROCEDE A CAPTURAR LA INFORMACION PARA SU ESCRITURA")

    resp = ""

    while True:
        leer_caracter()
        print("\nMATRICULA: ", end="", flush=True)
        matricula = leer_linea_consola()
        print("\nNOMBRE: ", end="", flush=True)
        nombre = leer_linea_consola()
        print("\nAPELLIDO: ", end="", flush=True)
        apellido = leer_linea_consola()
        print("\nINDICE [1.0-10.0]):  ", end="", flush=True)
        indice = leer_linea_consola()

        # si se requiere hacer operaciones
        # aritmeticas con indice
        # convertir con strtd en <stdlib>
        Escritura.write(f"{matricula} {nombre} {apellido} {indice}\n")
        print("\n\n ¿ OTRO REGISTRO A PROCESAR ? S/N:  ", end="", flush=True)
        resp = leer_letra()

        if not ((resp == 'S') or (resp == 's')):
            break

    # 1 || -> 1; 0 || 0 -> 0
    if Escritura is not None:
        Escritura.close()

    print(
        f"\n\nREGISTROS ESCRITOS EXITOSAMENTE, VERIFIQUE CON\ntype {NombreDeArchivo}\n")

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


def crear_archivo(nombre):
    try:
        return open(nombre, "x", encoding="utf-8")
    except OSError:
        return None


if __name__ == "__main__":
    raise SystemExit(main())
