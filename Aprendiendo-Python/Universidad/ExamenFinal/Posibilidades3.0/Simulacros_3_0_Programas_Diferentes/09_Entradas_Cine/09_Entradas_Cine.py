# SIMULACRO 09 - VENTA DE ENTRADAS DE CINE Seleccionar asientos, mostrar sala, cancelar entradas y total recaudado. Practica: matriz int[5][6], for anidados, funciones, switch y fstream.
import sys

FILAS = 5
COLUMNAS = 6
PRECIO = 350.00

asientos = [[0] * COLUMNAS for _ in range(FILAS)]


def cargar():
    archivo = abrir_r("asientos.txt")

    if archivo is None:
        return

    for i in range(0, FILAS):
        for j in range(0, COLUMNAS):
            datoValido1 = True

            try:
                asientos[i][j] = int(palabra_archivo(archivo))
            except (ValueError, EOFError, StopIteration):
                datoValido1 = False

            if not datoValido1:
                asientos[i][j] = 0

    if archivo is not None:
        archivo.close()


def guardar():
    archivo = abrir_w("asientos.txt")

    if archivo is None:
        print("No se pudo guardar la sala.\n", end="", flush=True)

        return

    for i in range(0, FILAS):
        for j in range(0, COLUMNAS):
            archivo.write(f"{asientos[i][j]} ")

        archivo.write("\n")

    if archivo is not None:
        archivo.close()


def mostrarSala():
    print("\n=== PANTALLA ===\n    1 2 3 4 5 6\n", end="", flush=True)

    for i in range(0, FILAS):
        print(f"F{i + 1}  ", end="", flush=True)

        for j in range(0, COLUMNAS):
            print(
                f"{(('L' if asientos[i][j] == 0 else 'X'))} ", end="", flush=True)

        print()

    print(
        f"L = libre, X = ocupado | RD$ {PRECIO:.2f} por entrada\n", end="", flush=True)


def cambiarAsiento(comprar):
    fila = 0
    columna = 0

    mostrarSala()
    print("Fila (1-5): ", end="", flush=True)
    fila = int(leer_palabra())
    print("Asiento (1-6): ", end="", flush=True)
    columna = int(leer_palabra())

    if (((fila < 1) or (fila > FILAS)) or (columna < 1)) or (columna > COLUMNAS):
        print("Asiento invalido.\n", end="", flush=True)

        return

    fila -= 1
    columna -= 1

    if comprar:
        if asientos[fila][columna] == 1:
            print("Asiento ocupado.\n", end="", flush=True)

            return

        asientos[fila][columna] = 1

        print(f"Entrada vendida: RD$ {PRECIO:.2f}")
    else:
        if asientos[fila][columna] == 0:
            print("Ese asiento ya esta libre.\n", end="", flush=True)

            return

        asientos[fila][columna] = 0

        print("Entrada cancelada.\n", end="", flush=True)

    guardar()


def reporte():
    ocupados = 0

    for i in range(0, FILAS):
        for j in range(0, COLUMNAS):
            if asientos[i][j] == 1:
                ocupados += 1

    print(f"Ocupados: {ocupados} | Libres: {FILAS * COLUMNAS - ocupados}")
    print(f"Valor de los boletos ocupados: RD$ {ocupados * PRECIO:.2f}")


def main():
    cargar()

    opcion = 0

    while True:
        print("\n=== CINE ===\n1. Mostrar asientos\n2. Comprar entrada\n3. Cancelar entrada\n4. Reporte de sala\n0. Salir\nOpcion: ", end="", flush=True)
        opcion = int(leer_palabra())

        if opcion == 1:
            mostrarSala()
        elif opcion == 2:
            cambiarAsiento(True)
        elif opcion == 3:
            cambiarAsiento(False)
        elif opcion == 4:
            reporte()
        elif opcion == 0:
            pass
        else:
            print("Opcion invalida.\n", end="", flush=True)

        if opcion == 0:
            break

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())


def palabra_archivo(archivo):
    letra = archivo.read(1)

    while letra and letra.isspace():
        letra = archivo.read(1)

    if not letra:
        raise EOFError

    palabra = letra

    while True:
        posicion = archivo.tell()
        letra = archivo.read(1)

        if not letra or letra.isspace():
            archivo.seek(posicion)

            return palabra

        palabra += letra


def abrir_r(nombre):
    try:
        return open(nombre, "r", encoding="utf-8")
    except OSError:
        return None


def abrir_w(nombre):
    try:
        return open(nombre, "w", encoding="utf-8")
    except OSError:
        return None


if __name__ == "__main__":
    raise SystemExit(main())
