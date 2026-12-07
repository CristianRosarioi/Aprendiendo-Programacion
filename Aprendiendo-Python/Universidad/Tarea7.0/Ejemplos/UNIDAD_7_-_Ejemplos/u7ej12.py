# Programa que agrega registros a un archivo (los registros no tendran datos)
import struct
from dataclasses import dataclass


@dataclass
class InventoryItem:
    desc: str = ""
    qty: int = 0
    price: float = 0.0


DESC_SIZE = 31
NUM_RECORDS = 5


def main():
    # Crea una estructura vacia
    record = InventoryItem("", 0, 0.0)

    # Abrimos el archivo en modo binario y solo escritura
    inventory = None

    inventory = abrir_binario("invent.dat", "w")

    # Escribimos los registros en blanco
    for count in range(0, NUM_RECORDS):
        print(f"Escribiendo el record {count}")
        escribirInventoryItem(inventory, record)

    # Cerrar el archivo
    if inventory is not None:
        inventory.close()

    return 0


def abrir_binario(nombre, modo):
    try:
        return open(nombre, modo + "b")
    except OSError:
        return None


def escribirInventoryItem(archivo, dato):
    archivo.write(struct.pack(
        "<31sxi4xd", dato.desc.encode("utf-8"), dato.qty, dato.price))


if __name__ == "__main__":
    raise SystemExit(main())
