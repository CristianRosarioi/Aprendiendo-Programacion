# Este programa demuestra el uso de la funcion seekg().
def main():
    ch = ""

    # Abre un archivo de solo lectura
    file = None

    file = abrir_binario("letters.txt", "r")

    # Nos movemos 5 bytes desde el inicio del archivo
    # (al 6to byte) y leemos el caracter que hay ahi
    file.seek(5, 0)
    byteLeido1 = file.read(1)

    if byteLeido1:
        ch = byteLeido1.decode("latin-1")

    print(f"5 bytes desde el inicio: {ch}")

    # Nos movemos al 10mo byte desde el fin del archivo
    # y leemos el caracter que hay ahi
    file.seek(-10, 2)
    byteLeido2 = file.read(1)

    if byteLeido2:
        ch = byteLeido2.decode("latin-1")

    print(f"10mo byte desde el fin: {ch}")

    # Movemos 3 bytes desde la posicion actual
    # (al 4to byte) y leemos el caracter que hay ahi
    file.seek(3, 1)
    byteLeido3 = file.read(1)

    if byteLeido3:
        ch = byteLeido3.decode("latin-1")

    print(f"3 bytes desde la poscion actual: {ch}")

    if file is not None:
        file.close()

    return 0


def abrir_binario(nombre, modo):
    try:
        return open(nombre, modo + "b")
    except OSError:
        return None


if __name__ == "__main__":
    raise SystemExit(main())
