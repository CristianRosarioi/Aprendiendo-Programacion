# Este programa muestra el contenido del archivo de inventario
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

    # Define la estructura para almacenar el registro
    # Abre el archivo de solo lectura y modo binario
    inventory = None

    inventory = abrir_binario("invent.dat", "r")

    fininventory = False

    # Leemos y mostramos los registros
    # Leemos el 1er record
    registroLeido0 = leerInventoryItem(inventory)

    fininventory = registroLeido0 is None

    if registroLeido0 is not None:
        record = registroLeido0

    # Mientras no encontremos el fin del archivo
    # iteramos con un ciclo while desplegando y leyendo
    # el contenido del archivo
    while not fininventory:
        print("Descripcion: ", end="", flush=True)
        print(f"{record.desc}")
        print("Cantidad   : ", end="", flush=True)
        print(f"{record.qty}")
        print("Precio     : ", end="", flush=True)
        print(f"{record.price:.6g}\n")
        registroLeido1 = leerInventoryItem(inventory)

        fininventory = registroLeido1 is None

        if registroLeido1 is not None:
            record = registroLeido1

    # Cerrar el archivo
    if inventory is not None:
        inventory.close()

    return 0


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


if __name__ == "__main__":
    raise SystemExit(main())
