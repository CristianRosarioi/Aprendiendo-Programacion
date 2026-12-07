# Sigue los datos desde el mensaje «CUADRE DE VENTAS» hasta «No se encontraron ventas de este usuario».
def main():
    usuario = ""
    fecha = ""
    linea = ""
    cliente = ""
    recibo = 0
    cantidadVentas = 0
    monto = 0.0
    totalVendido = 0

    # Solicitar el vendedor y la fecha
    print("======= CUADRE DE VENTAS =======")
    print("\nIntroduzca el usuario: ", end="", flush=True)
    usuario = input()
    print("Introduzca la fecha (dd/mm/aaaa): ", end="", flush=True)
    fecha = input()

    # Abrir el archivo para lectura
    archivo = abrir_r("ventas.txt")

    if archivo is None:
        print("Error al abrir ventas.txt")

        return 0

    # Saltar las dos lineas del encabezado
    linea = (leer_linea(archivo) or "")
    linea = (leer_linea(archivo) or "")
    print(f"\nVentas de: {usuario}")
    print(f"Fecha: {fecha}")
    print("\n--------------------------------------------")

    # Recorrer las ventas guardadas
    while True:
        lineaLeida1 = leer_linea(archivo)

        if lineaLeida1 is not None:
            linea = lineaLeida1

        if lineaLeida1 is None:
            break

        # Validar que la fila contenga los datos
        if len(linea) >= 84:
            # Comparar el usuario y la fecha
            if (linea.find(usuario + " (") == 12) and (linea[69:69 + 10] == fecha):
                # Obtener los datos de la venta
                recibo = int(linea[0:0 + 12])

                cliente = linea[39:39 + 30]

                monto = float(linea[83:])
                print(f"Recibo: {recibo}")
                print(f"Cliente: {cliente}")
                print(f"Total: RD$ {monto:.2f}")
                print("--------------------------------------------")

                # Acumular las ventas
                totalVendido += monto
                cantidadVentas += 1

    # Mostrar los resultados
    if cantidadVentas > 0:
        print(f"\nCantidad de ventas: {cantidadVentas}")
        print(f"TOTAL VENDIDO: RD$ {totalVendido:.2f}")
    else:
        print("\nNo se encontraron ventas de este usuario en esa fecha.")

    # Cerrar el archivo
    if archivo is not None:
        archivo.close()

    return 0


def leer_linea(archivo):
    linea = archivo.readline() if archivo is not None else ""

    return linea.rstrip("\n") if linea else None


def abrir_r(nombre):
    try:
        return open(nombre, "r", encoding="utf-8")
    except OSError:
        return None


if __name__ == "__main__":
    raise SystemExit(main())
