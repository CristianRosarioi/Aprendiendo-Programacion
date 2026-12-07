# Práctica asescrlect0: sigue los argumentos, los valores iniciales y el resultado del código.
import os

linea = ""


def main():
    # VARIABLES PARA CAPTURAR LOS CAMPOS DE LOS REGISTROS
    nombre = "Hotel Estudiantes"
    hab = 103
    precio = 265.09

    # APERTURA DEL ARCHIVO PARA ESCRITURA
    escritor = abrir_a("Hoteles.txt")

    if escritor is None:
        print("\nError !! ")

        raise SystemExit(0)

    escritor.write(f"{nombre} {hab} {precio:.6g}\n")

    if escritor is not None:
        escritor.close()

    # APERTURA DEL ARCHIVO PARA LECTURA
    lector = abrir_r("Hoteles.txt")

    if lector is None:
        print("\nError !! ")

        raise SystemExit(0)

    # LECTURA Y VISUALIZACIÓN DE REGISTROS
    while not (lector is None or lector.tell() == os.fstat(lector.fileno()).st_size):
        linea = (leer_linea(lector) or "")
        print(f"\n{linea}", end="", flush=True)

    if lector is not None:
        lector.close()

    print("\n")

    return 0


def leer_linea(archivo):
    linea = archivo.readline() if archivo is not None else ""

    return linea.rstrip("\n") if linea else None


def abrir_r(nombre):
    try:
        return open(nombre, "r", encoding="utf-8")
    except OSError:
        return None


def abrir_a(nombre):
    try:
        return open(nombre, "a", encoding="utf-8")
    except OSError:
        return None


if __name__ == "__main__":
    raise SystemExit(main())
