# Práctica asleer0c: sigue los argumentos, los valores iniciales y el resultado del código.
import os


def main():
    linea = ""

    leer = abrir_r("fff.dat")

    while not (leer is None or leer.tell() == os.fstat(leer.fileno()).st_size):
        linea = (leer_linea(leer) or "")
        print(f"{linea}")

        # quitar endl y probar
    if leer is not None:
        leer.close()

    return 0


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
