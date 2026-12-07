# SIMULACRO 11 - TORNEO DE JUGADORES CON VECTOR Registrar jugadores, sumar puntos, ordenar resultados y guardar torneo. Practica: vector, struct, funciones, ciclos, bubble sort, fstream.
import sys
import copy
from dataclasses import dataclass


@dataclass
class Jugador:
    nombre: str = ""
    puntos: int = 0


jugadores = []


def buscar(nombre):
    for i in range(0, int(len(jugadores))):
        if jugadores[i].nombre == nombre:
            return i

    return -1


def cargar():
    archivo = abrir_r("torneo.txt")

    if archivo is None:
        return

    j = Jugador()

    while True:
        lineaLeida1 = leer_linea(archivo)

        if lineaLeida1 is not None:
            j.nombre = lineaLeida1

        if lineaLeida1 is None:
            break

        if j.nombre == "":
            continue

        datoValido2 = True

        try:
            j.puntos = int(palabra_archivo(archivo))
        except (ValueError, EOFError, StopIteration):
            datoValido2 = False

        if not datoValido2:
            break

        archivo.readline()
        jugadores.append(copy.deepcopy(j))

    if archivo is not None:
        archivo.close()


def guardar():
    archivo = abrir_w("torneo.txt")

    if archivo is None:
        print("Error al guardar.\n", end="", flush=True)

        return

    for i in range(0, int(len(jugadores))):
        archivo.write(f"{jugadores[i].nombre}\n{jugadores[i].puntos}\n")

    if archivo is not None:
        archivo.close()


def registrar():
    j = Jugador()
    descartar_linea()
    print("Nombre del jugador: ", end="", flush=True)
    j.nombre = leer_linea_consola()

    if (j.nombre == "") or (buscar(j.nombre) != -1):
        print("Nombre vacio o repetido.\n", end="", flush=True)

        return

    j.puntos = 0

    jugadores.append(copy.deepcopy(j))
    guardar()
    print("Jugador registrado.\n", end="", flush=True)


def sumarPuntos():
    nombre = ""

    descartar_linea()
    print("Nombre: ", end="", flush=True)
    nombre = leer_linea_consola()
    i = buscar(nombre)

    if i == -1:
        print("No existe.\n", end="", flush=True)

        return

    puntos = 0

    print("Puntos ganados (positivos): ", end="", flush=True)
    puntos = int(leer_palabra())

    if puntos <= 0:
        print("Puntos invalidos.\n", end="", flush=True)

        return

    jugadores[i].puntos += puntos

    guardar()
    print("Puntuacion actualizada.\n", end="", flush=True)


def clasificacion():
    # Copia del vector para no modificar el orden de registro original.
    ordenados = jugadores

    for i in range(0, int(len(ordenados))):
        j = 0

        while j + 1 < int(len(ordenados)) - i:
            if ordenados[j].puntos < ordenados[j + 1].puntos:
                temp = ordenados[j]
                ordenados[j] = ordenados[j + 1]
                ordenados[j + 1] = temp

            j += 1

    if len(ordenados) == 0:
        print("Sin jugadores.\n", end="", flush=True)

    for i in range(0, int(len(ordenados))):
        print(
            f"{i + 1}. {ordenados[i].nombre} - {ordenados[i].puntos} puntos\n", end="", flush=True)


def main():
    cargar()

    opcion = 0

    while True:
        print("\n=== TORNEO ===\n1. Registrar jugador\n2. Sumar puntos\n3. Clasificacion\n0. Salir\nOpcion: ", end="", flush=True)
        opcion = int(leer_palabra())

        if opcion == 1:
            registrar()
        elif opcion == 2:
            sumarPuntos()
        elif opcion == 3:
            clasificacion()
        elif opcion == 0:
            pass
        else:
            print("Opcion invalida.\n", end="", flush=True)

        if opcion == 0:
            break

    return 0


# Conserva el separador de la última palabra para los ejemplos que luego leen una línea.
pendiente = ""


def leer_caracter():
    global pendiente

    if pendiente:
        caracter, pendiente = pendiente, ""

        return caracter

    return sys.stdin.read(1)


def leer_letra():
    caracter = leer_caracter()

    while caracter and caracter.isspace():
        caracter = leer_caracter()

    if not caracter:
        raise EOFError("Se esperaba otro dato")

    return caracter


def leer_palabra():
    global pendiente
    palabra = leer_letra()
    caracter = leer_caracter()

    while caracter and not caracter.isspace():
        palabra += caracter

        caracter = leer_caracter()

    pendiente = caracter

    return palabra


def leer_linea_consola():
    inicial = leer_caracter()

    if inicial in ("", "\n"):
        return ""

    return inicial + sys.stdin.readline().rstrip("\n")


def descartar_linea():
    leer_linea_consola()


def leer_linea(archivo):
    linea = archivo.readline() if archivo is not None else ""

    return linea.rstrip("\n") if linea else None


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
