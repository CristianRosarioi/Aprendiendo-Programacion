# Práctica asleer0a: sigue los argumentos, los valores iniciales y el resultado del código.
import os


def main():
    palabra = ""

    leer = abrir_r("fff.dat")

    while not (leer is None or leer.tell() == os.fstat(leer.fileno()).st_size):
        palabra = palabra_archivo(leer)

        # lee palabra por palabra
        print(f"{palabra}")

        # muestra palabra
    if leer is not None:
        leer.close()

    return 0


def palabra_archivo(archivo):
    letra = archivo.read(1)

    while letra and letra.isspace():
        letra = archivo.read(1)

    if not letra:
        raise EOFError

    palabra = letra

    while True:
        posicion = archivo.tell()
        letra = archivo.read(1)

        if not letra or letra.isspace():
            archivo.seek(posicion)

            return palabra

        palabra += letra


def abrir_r(nombre):
    try:
        return open(nombre, "r", encoding="utf-8")
    except OSError:
        return None


if __name__ == "__main__":
    raise SystemExit(main())
