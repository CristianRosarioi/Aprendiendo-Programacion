# Sigue los datos desde el mensaje «ERROR ABRIENDO EL ARCHIVO DE TEXTO».
import os


def main():
    line = ""

    leer = abrir_r("fff.dat")

    if leer is not None:
        while not (leer is None or leer.tell() == os.fstat(leer.fileno()).st_size):
            # Verifica la apertura
            line = (leer_linea(leer) or "")
            print(f"{line}")
    else:
        print("\nERROR ABRIENDO EL ARCHIVO DE TEXTO\n", end="", flush=True)

        raise SystemExit(1)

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
