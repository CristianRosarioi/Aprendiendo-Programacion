# ********************************************************************************
def main():
    dataFile = None

    print("Abriendo archivo...\n", end="", flush=True)

    # Abre el archivo en modo APPEND (agregar)
    dataFile = abrir_a("texto.txt")
    print("Escribiendo mas data en el archivo.\n", end="", flush=True)
    dataFile.write("Canario\n")
    dataFile.write("Pico Cruzado\n")
    dataFile.write("Lechuza Cara Ceniza\n")
    dataFile.write("Cigua Palmera\n")
    print("Cerrando el archivo.\n", end="", flush=True)

    # Cierra el archivo
    if dataFile is not None:
        dataFile.close()

    print("Fin.\n", end="", flush=True)

    return 0


def abrir_a(nombre):
    try:
        return open(nombre, "a", encoding="utf-8")
    except OSError:
        return None


if __name__ == "__main__":
    raise SystemExit(main())
