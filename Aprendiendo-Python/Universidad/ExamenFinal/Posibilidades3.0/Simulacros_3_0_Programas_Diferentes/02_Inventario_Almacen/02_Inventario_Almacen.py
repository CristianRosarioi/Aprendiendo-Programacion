# SIMULACRO 02 - INVENTARIO DE ALMACEN Sistema nuevo: registrar articulos, reponer, despachar, cambiar precio. Practica: struct, arreglos, funciones, switch, persistencia en .txt.
import sys
from dataclasses import dataclass


@dataclass
class Producto:
    codigo: str = ""
    nombre: str = ""
    precio: float = 0.0
    stock: int = 0


MAX = 40

productos = [Producto() for _ in range(MAX)]

cantidad = 0


def posicion(codigo):
    for i in range(0, cantidad):
        if productos[i].codigo == codigo:
            return i

    return -1


def cargar():
    global cantidad
    archivo = abrir_r("almacen.txt")

    if archivo is None:
        return

    while True:
        condicion2 = cantidad < MAX

        if condicion2:
            lineaLeida1 = leer_linea(archivo)

            if lineaLeida1 is not None:
                productos[cantidad].codigo = lineaLeida1

            condicion2 = lineaLeida1 is not None

        if not condicion2:
            break

        if productos[cantidad].codigo == "":
            continue

        lineaLeida3 = leer_linea(archivo)

        if lineaLeida3 is not None:
            productos[cantidad].nombre = lineaLeida3

        if lineaLeida3 is None:
            break

        datoValido4 = True

        try:
            productos[cantidad].precio = float(palabra_archivo(archivo))
            productos[cantidad].stock = int(palabra_archivo(archivo))
        except (ValueError, EOFError, StopIteration):
            datoValido4 = False

        if not datoValido4:
            break

        archivo.readline()

        cantidad += 1

    if archivo is not None:
        archivo.close()


def guardar():
    archivo = abrir_w("almacen.txt")

    if archivo is None:
        print("No se pudo guardar el inventario.\n", end="", flush=True)

        return

    for i in range(0, cantidad):
        archivo.write(
            f"{productos[i].codigo}\n{productos[i].nombre}\n{productos[i].precio:.6g} {productos[i].stock}\n")

    if archivo is not None:
        archivo.close()


def listar():
    print(f"{"Codigo":<9}{"Producto":<25}{"Precio":<12}Stock\n",
          end="", flush=True)

    for i in range(0, cantidad):
        print(
            f"{productos[i].codigo:<9}{productos[i].nombre:<25}{productos[i].precio:<12.2f}{productos[i].stock}")


def agregar():
    global cantidad

    if cantidad >= MAX:
        print("Inventario lleno.\n", end="", flush=True)

        return

    p = Producto()
    descartar_linea()
    print("Codigo: ", end="", flush=True)
    p.codigo = leer_linea_consola()

    if (p.codigo == "") or (posicion(p.codigo) != -1):
        print("Codigo vacio o repetido.\n", end="", flush=True)

        return

    print("Nombre: ", end="", flush=True)
    p.nombre = leer_linea_consola()
    print("Precio: ", end="", flush=True)
    p.precio = float(leer_palabra())
    print("Existencia inicial: ", end="", flush=True)
    p.stock = int(leer_palabra())

    if ((p.precio <= 0) or (p.stock < 0)) or (p.nombre == ""):
        print("Datos invalidos.\n", end="", flush=True)

        return

    productos[cantidad] = p
    cantidad += 1

    guardar()
    print("Producto agregado.\n", end="", flush=True)


def movimiento(tipo):
    codigo = ""

    descartar_linea()
    print("Codigo del producto: ", end="", flush=True)
    codigo = leer_linea_consola()
    i = posicion(codigo)

    if i == -1:
        print("Producto inexistente.\n", end="", flush=True)

        return

    if tipo == 3:
        nuevo = 0.0

        print("Nuevo precio: ", end="", flush=True)
        nuevo = float(leer_palabra())

        if nuevo <= 0:
            print("Precio invalido.\n", end="", flush=True)

            return

        productos[i].precio = nuevo
    else:
        unidades = 0

        print("Cantidad de unidades: ", end="", flush=True)
        unidades = int(leer_palabra())

        if unidades <= 0:
            print("Cantidad invalida.\n", end="", flush=True)

            return

        if tipo == 1:
            productos[i].stock += unidades
        else:
            if unidades > productos[i].stock:
                print("No hay suficientes unidades.\n", end="", flush=True)

                return

            productos[i].stock -= unidades

    guardar()
    print("Inventario actualizado.\n", end="", flush=True)


def main():
    cargar()

    opcion = 0

    while True:
        print("\n=== ALMACEN ===\n1. Ver articulos\n2. Nuevo articulo\n3. Reponer unidades\n4. Despachar unidades\n5. Cambiar precio\n0. Salir\nOpcion: ", end="", flush=True)
        opcion = int(leer_palabra())

        if opcion == 1:
            listar()
        elif opcion == 2:
            agregar()
        elif opcion == 3:
            movimiento(1)
        elif opcion == 4:
            movimiento(2)
        elif opcion == 5:
            movimiento(3)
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
