# Este programa usa el objeto fstream para escribir data en un archivo.
def main():
    dataFile = None
    archivoTXT = ""

    print("Nombre del archivo: ", end="", flush=True)
    archivoTXT = input()
    print("Abriendo archivo...\n", end="", flush=True)
    dataFile = abrir_w(archivoTXT)

    # Abierto para escritura
    # dataFile.open(argv[1], ios::out); // Abierto para escritura
    print("Ahora escribiremos data en el archivo.\n", end="", flush=True)
    dataFile.write("Diany Martinez\n")
    dataFile.write("Jeyson Ortega\n")
    dataFile.write("Yeimy Jimenez\n")
    dataFile.write("Maria Duran\n")
    dataFile.write("Angel Grullon\n")

    if dataFile is not None:
        dataFile.close()

    # Cerrar archivo
    print("Fin.\n", end="", flush=True)

    return 0


def abrir_w(nombre):
    try:
        return open(nombre, "w", encoding="utf-8")
    except OSError:
        return None


if __name__ == "__main__":
    raise SystemExit(main())
