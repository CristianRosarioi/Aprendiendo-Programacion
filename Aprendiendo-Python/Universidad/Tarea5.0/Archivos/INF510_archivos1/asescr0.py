# Práctica asescr0: sigue los argumentos, los valores iniciales y el resultado del código.
def main():
    escribir = abrir_w("fff.dat")
    escribir.write("\nEscritura de archivo de texto\n")
    escribir.write("\nUsando los recursos de fstream\n")

    if escribir is not None:
        escribir.close()

    return 0


def abrir_w(nombre):
    try:
        return open(nombre, "w", encoding="utf-8")
    except OSError:
        return None


if __name__ == "__main__":
    raise SystemExit(main())
