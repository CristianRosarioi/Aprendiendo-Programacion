# Sigue los datos desde el mensaje «Numero de factura» hasta «Monto neto».
import sys
from dataclasses import dataclass


@dataclass
class Factura:
    factNumero: int = 0
    factCliente: str = ""
    factFecha: str = ""
    factMonto: float = 0.0
    factDescuento: float = 0.0
    factNeto: float = 0.0


factura = Factura()


def main():
    print("Numero de factura: ", end="", flush=True)
    factura.factNumero = int(leer_palabra())
    leer_caracter()
    print("Cliente: ", end="", flush=True)
    factura.factCliente = leer_linea_consola()
    print("Fecha: ", end="", flush=True)
    factura.factFecha = leer_linea_consola()
    print("Monto bruto: ", end="", flush=True)
    factura.factMonto = float(leer_palabra())

    if factura.factMonto >= 50000:
        factura.factDescuento = factura.factMonto * 0.14
    elif factura.factMonto >= 30000:
        factura.factDescuento = factura.factMonto * 0.10
    elif factura.factMonto >= 20000:
        factura.factDescuento = factura.factMonto * 0.07
    else:
        factura.factDescuento = 0

    factura.factNeto = factura.factMonto - factura.factDescuento

    print("\nDatos de la factura:")
    print(f"Numero: {factura.factNumero}")
    print(f"Cliente: {factura.factCliente}")
    print(f"Fecha: {factura.factFecha}")
    print(f"Monto bruto: {factura.factMonto:.2f}")
    print(f"Descuento: {factura.factDescuento:.2f}")
    print(f"Monto neto: {factura.factNeto:.2f}")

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


if __name__ == "__main__":
    raise SystemExit(main())
