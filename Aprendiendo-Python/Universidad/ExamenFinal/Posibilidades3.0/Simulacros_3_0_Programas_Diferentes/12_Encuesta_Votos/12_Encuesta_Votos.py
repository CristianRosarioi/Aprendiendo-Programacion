# SIMULACRO 12 - ENCUESTA DE PREFERENCIAS Registrar respuestas, mostrar porcentajes y la opcion mas elegida. Practica: arreglo contador, funciones, switch, ciclos y archivos. Encuesta ficticia sobre metodos de transporte, no un sistema electoral.
import sys

OPCIONES = 4
votos = [0, 0, 0, 0]
nombres = ["Autobus", "Motor", "Carro", "Bicicleta"]


def cargar():
    archivo = abrir_r("encuesta.txt")

    if archivo is None:
        return

    for i in range(0, OPCIONES):
        datoValido1 = True

        try:
            votos[i] = int(palabra_archivo(archivo))
        except (ValueError, EOFError, StopIteration):
            datoValido1 = False

        if not datoValido1:
            votos[i] = 0

    if archivo is not None:
        archivo.close()


def guardar():
    archivo = abrir_w("encuesta.txt")

    if archivo is None:
        print("Error al guardar.\n", end="", flush=True)

        return

    for i in range(0, OPCIONES):
        archivo.write(f"{votos[i]}\n")

    if archivo is not None:
        archivo.close()


def registrar():
    opcion = 0

    print("\n¿Que transporte utilizas mas?\n", end="", flush=True)

    for i in range(0, OPCIONES):
        print(f"{i + 1}. {nombres[i]}")

    print("Respuesta (1-4): ", end="", flush=True)
    opcion = int(leer_palabra())

    if (opcion < 1) or (opcion > OPCIONES):
        print("Respuesta invalida.\n", end="", flush=True)

        return

    votos[opcion - 1] += 1

    guardar()
    print("Respuesta registrada.\n", end="", flush=True)


def reporte():
    total = 0
    mayor = 0
    ganador = 0

    for i in range(0, OPCIONES):
        total += votos[i]

    if total == 0:
        print("Todavia no hay respuestas.\n", end="", flush=True)

        return

    for i in range(0, OPCIONES):
        porcentaje = votos[i] * 100.0 / total

        print(
            f"{nombres[i]}: {votos[i]} respuestas ({porcentaje:.2f}%)\n", end="", flush=True)

        if votos[i] > mayor:
            mayor = votos[i]
            ganador = i

    print(f"Total: {total} | Mas elegido: {nombres[ganador]}")


def main():
    cargar()

    opcion = 0

    while True:
        print("\n=== ENCUESTA ===\n1. Registrar respuesta\n2. Ver resultados\n0. Salir\nOpcion: ", end="", flush=True)
        opcion = int(leer_palabra())

        if opcion == 1:
            registrar()
        elif opcion == 2:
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
