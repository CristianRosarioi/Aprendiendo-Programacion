# Sigue printMessage en el programa y observa la salida «Cantidad de veces que me han llamado».
cantidadDeLlamadas = 0


def main():
    for i in range(0, 10):
        printMessage()

    return 0


def printMessage():
    global cantidadDeLlamadas

    cantidadDeLlamadas += 1

    print(f"Cantidad de veces que me han llamado: {cantidadDeLlamadas}")


if __name__ == "__main__":
    raise SystemExit(main())
