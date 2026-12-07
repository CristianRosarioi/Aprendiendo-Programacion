# Sigue los datos desde el mensaje «La 3ra fecha es» hasta «Fecha».
def main():
    BYTES_READ_WRITE = 8
    fecha = ""
    bytes = 0
    skip = 0
    file = None

    file = abrir_binario("fechas.txt", "r+")
    file.seek(16, 0)
    bloque1 = file.read(BYTES_READ_WRITE)

    if len(bloque1) == BYTES_READ_WRITE:
        fecha = bloque1.split(b"\0", 1)[0].decode("utf-8")

    print(f"La 3ra fecha es: {fecha}")
    file.seek(int((6 * BYTES_READ_WRITE)), 0)
    bloque2 = file.read(BYTES_READ_WRITE)

    if len(bloque2) == BYTES_READ_WRITE:
        fecha = bloque2.split(b"\0", 1)[0].decode("utf-8")

    print(f"La 7ma fecha es: {fecha}")
    file.seek(0, 2)
    bytes = file.tell()
    print(f"\nEl archivo tiene {bytes} bytes.\n", end="", flush=True)
    print("\nEntre una nueva fecha (YYYYMMDD): ", end="", flush=True)
    fecha = input()[:9 - 1]
    file.write(fecha.encode("utf-8")
               [:BYTES_READ_WRITE].ljust(BYTES_READ_WRITE, b"\0"))

    bytes += BYTES_READ_WRITE

    file.seek(0, 0)

    skip = 0

    while (skip * BYTES_READ_WRITE) != bytes:
        file.seek(skip * BYTES_READ_WRITE, 0)
        bloque3 = file.read(BYTES_READ_WRITE)

        if len(bloque3) == BYTES_READ_WRITE:
            fecha = bloque3.split(b"\0", 1)[0].decode("utf-8")

        skip += 1

        print(f"Fecha {skip}: {fecha}")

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
