# Lee cada carácter una vez. En el original se consulta eof antes de leer y se imprime por segunda vez el último carácter.
def main():
    leer = None

    leer = abrir_binario("arch1.dat", "r")

    finleer = False
    car = ""

    while True:
        byteLeido1 = leer.read(1)

        finleer = not byteLeido1

        if byteLeido1:
            car = byteLeido1.decode("latin-1")

        if finleer:
            break

        print(f"{car}", end="", flush=True)

    if leer is not None:
        leer.close()

    return 0


def abrir_binario(nombre, modo):
    try:
        return open(nombre, modo + "b")
    except OSError:
        return None


if __name__ == "__main__":
    raise SystemExit(main())
