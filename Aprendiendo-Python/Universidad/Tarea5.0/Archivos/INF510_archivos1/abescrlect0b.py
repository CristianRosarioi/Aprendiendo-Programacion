# Sigue los datos desde el mensaje «ERROR ABRIENDO EL ARCHIVO DE TEXTO».
import struct


def main():
    num = 123.456
    x = 0.0
    escr_leer = None

    escr_leer = abrir_binario("arch4.bin", "r+")

    if escr_leer is not None:
        escr_leer.write(struct.pack("<d", num))
        escr_leer.seek(0, 0)
        bloque1 = escr_leer.read(8)

        if len(bloque1) == 8:
            x = struct.unpack("<d", bloque1)[0]

        print(f"{x:.6g}")
    else:
        print("\nERROR ABRIENDO EL ARCHIVO DE TEXTO\n", end="", flush=True)

        raise SystemExit(1)

    if escr_leer is not None:
        escr_leer.close()

    return 0


def abrir_binario(nombre, modo):
    try:
        return open(nombre, modo + "b")
    except OSError:
        return None


if __name__ == "__main__":
    raise SystemExit(main())
