# Sigue los datos desde el mensaje «ERROR ABRIENDO EL ARCHIVO DE TEXTO».
def main():
    car = 'F'
    escr_leer = None

    escr_leer = abrir_binario("arch3.dat", "r+")

    if escr_leer is not None:
        escr_leer.write(car.encode("latin-1"))

        # escribe el contenido de car en el archivo
        escr_leer.seek(0, 0)

        # va al principio del archivo
        byteLeido1 = escr_leer.read(1)

        if byteLeido1:
            car = byteLeido1.decode("latin-1")

        # lee el caracter apuntado
        print(f"\n{car}")

        # muestra el caracter leido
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
