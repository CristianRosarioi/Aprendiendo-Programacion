# SIMULACRO 04 - AGENDA DE CONTACTOS Permite registrar, buscar, eliminar y listar contactos desde contactos.txt. Practica: struct, arreglos, getline, for, switch y fstream.
import sys
from dataclasses import dataclass


@dataclass
class Contacto:
    nombre: str = ""
    telefono: str = ""
    correo: str = ""


MAX = 100

contactos = [Contacto() for _ in range(MAX)]

cantidad = 0


def cargar():
    global cantidad
    archivo = abrir_r("contactos.txt")

    if archivo is None:
        return

    while True:
        condicion2 = cantidad < MAX

        if condicion2:
            lineaLeida1 = leer_linea(archivo)

            if lineaLeida1 is not None:
                contactos[cantidad].nombre = lineaLeida1

            condicion2 = lineaLeida1 is not None

        if not condicion2:
            break

        if contactos[cantidad].nombre == "":
            continue

        lineaLeida3 = leer_linea(archivo)

        if lineaLeida3 is not None:
            contactos[cantidad].telefono = lineaLeida3

        if lineaLeida3 is None:
            break

        lineaLeida4 = leer_linea(archivo)

        if lineaLeida4 is not None:
            contactos[cantidad].correo = lineaLeida4

        if lineaLeida4 is None:
            break

        cantidad += 1

    if archivo is not None:
        archivo.close()


def guardar():
    archivo = abrir_w("contactos.txt")

    if archivo is None:
        print("Error de escritura.\n", end="", flush=True)

        return

    for i in range(0, cantidad):
        archivo.write(
            f"{contactos[i].nombre}\n{contactos[i].telefono}\n{contactos[i].correo}\n")

    if archivo is not None:
        archivo.close()


def registrar():
    global cantidad

    if cantidad == MAX:
        print("Agenda llena.\n", end="", flush=True)

        return

    c = Contacto()
    descartar_linea()
    print("Nombre: ", end="", flush=True)
    c.nombre = leer_linea_consola()
    print("Telefono: ", end="", flush=True)
    c.telefono = leer_linea_consola()
    print("Correo: ", end="", flush=True)
    c.correo = leer_linea_consola()

    if (c.nombre == "") or (c.telefono == ""):
        print("Faltan datos obligatorios.\n", end="", flush=True)

        return

    contactos[cantidad] = c
    cantidad += 1

    guardar()
    print("Contacto guardado.\n", end="", flush=True)


def listar():
    if cantidad == 0:
        print("Agenda vacia.\n", end="", flush=True)

    for i in range(0, cantidad):
        print(
            f"{i + 1}. {contactos[i].nombre} | {contactos[i].telefono} | {contactos[i].correo}")


def buscar():
    texto = ""

    descartar_linea()
    print("Nombre o parte del nombre: ", end="", flush=True)
    texto = leer_linea_consola()

    encontrado = False

    for i in range(0, cantidad):
        if contactos[i].nombre.find(texto) != -1:
            print(
                f"{contactos[i].nombre} | {contactos[i].telefono} | {contactos[i].correo}")

            encontrado = True

    if not encontrado:
        print("No hay coincidencias.\n", end="", flush=True)


def eliminar():
    global cantidad

    numero = 0

    listar()
    print("Numero de contacto a eliminar: ", end="", flush=True)
    numero = int(leer_palabra())

    if (numero < 1) or (numero > cantidad):
        print("Numero invalido.\n", end="", flush=True)

        return

    for i in range(numero - 1, cantidad - 1):
        contactos[i] = contactos[i + 1]

    cantidad -= 1

    guardar()
    print("Contacto eliminado.\n", end="", flush=True)


def main():
    cargar()

    opcion = 0

    while True:
        print("\n=== AGENDA ===\n1. Registrar\n2. Listar\n3. Buscar\n4. Eliminar\n0. Salir\nOpcion: ", end="", flush=True)
        opcion = int(leer_palabra())

        if opcion == 1:
            registrar()
        elif opcion == 2:
            listar()
        elif opcion == 3:
            buscar()
        elif opcion == 4:
            eliminar()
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
