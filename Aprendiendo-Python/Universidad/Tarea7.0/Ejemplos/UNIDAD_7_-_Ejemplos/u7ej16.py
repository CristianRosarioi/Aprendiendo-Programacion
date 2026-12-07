# Sigue los datos desde el mensaje «Abriendo archivo» hasta «Fin del programa».
def main():
    dataFile = None

    print("Abriendo archivo...\n", end="", flush=True)
    dataFile = abrir_w("libros.txt")
    print("Escribiendo en el archivo...\n", end="", flush=True)
    dataFile.write("Expert Oracle PL/SQL\n")
    dataFile.write("Ruby On Rails\n")
    dataFile.write("Database Design Solutions\n")
    dataFile.write("Starting Out C++\n")
    dataFile.write("Oracle PL/SQL Best Practices\n")
    print("Cerrando archivo...\n", end="", flush=True)

    if dataFile is not None:
        dataFile.close()

    print("Fin del programa.\n", end="", flush=True)

    return 0


def abrir_w(nombre):
    try:
        return open(nombre, "w", encoding="utf-8")
    except OSError:
        return None


if __name__ == "__main__":
    raise SystemExit(main())
