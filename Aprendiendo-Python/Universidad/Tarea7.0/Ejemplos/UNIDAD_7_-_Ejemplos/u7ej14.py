# Este programa permite al usuario editar un registro en especifico
import sys
import struct
from dataclasses import dataclass


@dataclass
class InventoryItem:
    desc: str = ""
    qty: int = 0
    price: float = 0.0


DESC_SIZE = 31


def main():
    record = InventoryItem()

    # Almacena un registro
    recNum = 0

    # Almacena el numero del registro
    # Abre el archivo en modo binario y de lectura y escritura
    inventory = None

    inventory = abrir_binario("invent.dat", "r+")

    # Solicita el numero de record a editar
    print("Que record desea editar? ", end="", flush=True)
    recNum = int(leer_palabra())

    # Nos movemos a ese numero de record y lo leemos
    inventory.seek(recNum * 48, 0)
    registroLeido0 = leerInventoryItem(inventory)

    if registroLeido0 is not None:
        record = registroLeido0

    # Desplegamos su contenido
    print("Descripcion: ", end="", flush=True)
    print(f"{record.desc}")
    print("Cantidad   : ", end="", flush=True)
    print(f"{record.qty}")
    print("Precio     : ", end="", flush=True)
    print(f"{record.price:.6g}\n")

    # Solicitamos la nueva data
    print("Introduzca los nuevos datos:\n", end="", flush=True)
    print("Descripcion: ", end="", flush=True)
    leer_caracter()
    record.desc = leer_linea_consola()[:DESC_SIZE - 1]
    print("Cantidad   : ", end="", flush=True)
    record.qty = int(leer_palabra())
    print("Precio     : ", end="", flush=True)
    record.price = float(leer_palabra())

    # Nos movemos al inicio de la posicion de ese registro
    inventory.seek(recNum * 48, 0)

    # Escribimos el registro nuevo sobre la data existente
    escribirInventoryItem(inventory, record)

    # Cerramos el archivo
    if inventory is not None:
        inventory.close()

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


def abrir_binario(nombre, modo):
    try:
        return open(nombre, modo + "b")
    except OSError:
        return None


def leerInventoryItem(archivo):
    bloque = archivo.read(48) if archivo is not None else b""

    if len(bloque) != 48:
        return None

    dato = InventoryItem()
    campos = struct.unpack("<31sxi4xd", bloque)
    dato.desc = campos[0].split(b"\0", 1)[0].decode("utf-8", errors="replace")

    dato.qty = campos[1]
    dato.price = campos[2]

    return dato


def escribirInventoryItem(archivo, dato):
    archivo.write(struct.pack(
        "<31sxi4xd", dato.desc.encode("utf-8"), dato.qty, dato.price))


if __name__ == "__main__":
    raise SystemExit(main())
