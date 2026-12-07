# Sigue los datos desde el mensaje «Abriendo archivo» hasta «Fin del programa».
import os


def main():
    dataFile = None
    linea = ""

    print("Abriendo archivo...\n\n", end="", flush=True)
    dataFile = abrir_r("libros.txt")

    if dataFile is None:
        print("Error al abrir el archivo.\n", end="", flush=True)
        print("Puede que el archivo no exista.\n", end="", flush=True)
    else:
        print("Leyendo el archivo...\n", end="", flush=True)

        while not (dataFile is None or dataFile.tell() == os.fstat(dataFile.fileno()).st_size):
            linea = (leer_linea(dataFile) or "")
            print(f"{linea}")

        print("Cerrando archivo...\n", end="", flush=True)

        if dataFile is not None:
            dataFile.close()

    print("Fin del programa.\n", end="", flush=True)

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
