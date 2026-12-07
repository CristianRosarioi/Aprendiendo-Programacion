# Sigue mostrarMenu, calcularVenta en el programa y observa la salida «PRODUCTO».
import sys
from dataclasses import dataclass


@dataclass
class Producto:
    nombre: str = ""
    precio: float = 0.0
    cantidad: int = 0


def main():
    productos = [Producto() for _ in range(3)]

    opcion = 0
    totalGeneral = 0.0

    # Registrar los productos
    for i in range(0, 3):
        print(f"\nPRODUCTO {i + 1}")
        print("Nombre: ", end="", flush=True)
        productos[i].nombre = leer_palabra()
        print("Precio: ", end="", flush=True)
        productos[i].precio = float(leer_palabra())

        while productos[i].precio <= 0:
            print("Precio invalido. Intente otra vez: ", end="", flush=True)
            productos[i].precio = float(leer_palabra())

        print("Cantidad vendida: ", end="", flush=True)
        productos[i].cantidad = int(leer_palabra())

        while productos[i].cantidad < 0:
            print("Cantidad invalida. Intente otra vez: ", end="", flush=True)
            productos[i].cantidad = int(leer_palabra())

    while True:
        mostrarMenu()
        print("Seleccione una opcion: ", end="", flush=True)
        opcion = int(leer_palabra())

        if opcion == 1:
            print("\nLISTA DE PRODUCTOS")

            for i in range(0, 3):
                print(f"\nProducto: {productos[i].nombre}")
                print(f"Precio: {productos[i].precio:.2f}")
                print(f"Cantidad: {productos[i].cantidad}")
                print(
                    f"Total: {calcularVenta(productos[i].precio, productos[i].cantidad):.2f}")
        elif opcion == 2:
            totalGeneral = 0

            for i in range(0, 3):
                totalGeneral += calcularVenta(
                    productos[i].precio, productos[i].cantidad)

            print(f"\nTotal general de ventas: {totalGeneral:.2f}")
        elif opcion == 0:
            print("Programa finalizado.")
        else:
            print("Opcion invalida.")

        if opcion == 0:
            break

    return 0


def mostrarMenu():
    print("\n===== SISTEMA DE VENTAS =====")
    print("1. Mostrar productos")
    print("2. Calcular total de ventas")
    print("0. Salir")


def calcularVenta(precio, cantidad):
    total = 0.0
    total = precio * cantidad

    return total


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
