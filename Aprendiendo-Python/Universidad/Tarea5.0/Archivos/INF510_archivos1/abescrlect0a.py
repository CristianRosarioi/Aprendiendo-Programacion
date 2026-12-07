# Sigue los datos desde el mensaje «ERROR ABRIENDO EL ARCHIVO DE TEXTO».
def main():
    texto = "Archivos binarios solo como texto."
    cad = ""
    escr_leer = None

    escr_leer = abrir_binario("arch4.bin", "r+")

    if escr_leer is not None:
        escr_leer.write(texto.encode("utf-8")[:35].ljust(35, b"\0"))
        escr_leer.seek(0, 0)
        bloque1 = escr_leer.read(35)

        if len(bloque1) == 35:
            cad = bloque1.split(b"\0", 1)[0].decode("utf-8")

        print(f"{cad}")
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
