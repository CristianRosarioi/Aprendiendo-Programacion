# Práctica asleer1: sigue los argumentos, los valores iniciales y el resultado del código.
import sys
import os


def main():
    linea = ""
    NombreArchivo = ""

    print("\n\nEntre el nombre del archivo de texto a leer: ", end="", flush=True)
    NombreArchivo = leer_palabra()

    lee = None

    lee = abrir_r(NombreArchivo)

    # Crea un objeto para lectura
    if lee is None:
        print("\nError !! ")

        raise SystemExit(0)

    while not (lee is None or lee.tell() == os.fstat(lee.fileno()).st_size):
        if (lee is None) or (lee is None):
            print("\nError durante lectura de archivo", end="", flush=True)
            break
        else:
            # lee >> linea; // tambien, y es mas corto, pero no me gusta, (^_~)
            linea = (leer_linea(lee) or "")

            # Prefiero este, me es mas explicito
            print(f"\n{linea}", end="", flush=True)

    if lee is not None:
        lee.close()

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())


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
