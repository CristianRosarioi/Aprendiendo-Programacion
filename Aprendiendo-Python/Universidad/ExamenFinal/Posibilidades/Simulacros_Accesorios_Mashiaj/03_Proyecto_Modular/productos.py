# Carga el catálogo y consulta el nombre y el precio de cada producto.
import datos
from datos import abrir_r, leer_linea, palabra_archivo


def cargarMenu():
    archivo = abrir_r("menu.txt")

    if archivo is None:
        print("Error al abrir el archivo menu.txt")

        return False

    # Cada perfume ocupa dos lineas: nombre y precio
    while True:
        condicion2 = datos.totalProductos < datos.MAX_PRODUCTOS

        if condicion2:
            lineaLeida1 = leer_linea(archivo)

            if lineaLeida1 is not None:
                datos.nombresPerfumes[datos.totalProductos] = lineaLeida1

            condicion2 = lineaLeida1 is not None

        if not condicion2:
            break

        # Ignorar las lineas vacias del archivo
        if datos.nombresPerfumes[datos.totalProductos] == "":
            continue

        # Validar el precio del perfume
        datoValido3 = True

        try:
            datos.preciosPerfumes[datos.totalProductos] = float(
                palabra_archivo(archivo))
        except (ValueError, EOFError, StopIteration):
            datoValido3 = False

        if (not (datoValido3)) or (datos.preciosPerfumes[datos.totalProductos] <= 0):
            print("Error en los datos del archivo menu.txt")

            if archivo is not None:
                archivo.close()

            return False

        archivo.readline()

        datos.totalProductos += 1

    if datos.totalProductos == datos.MAX_PRODUCTOS:
        extra = ""

        # Revisar si existen mas productos, ignorando lineas vacias
        while True:
            lineaLeida4 = leer_linea(archivo)

            if lineaLeida4 is not None:
                extra = lineaLeida4

            if lineaLeida4 is None:
                break

            if extra != "":
                print(
                    f"Error: menu.txt permite un maximo de {datos.MAX_PRODUCTOS} productos.")

                if archivo is not None:
                    archivo.close()

                return False

    if archivo is not None:
        archivo.close()

    if datos.totalProductos == 0:
        print("El archivo menu.txt no contiene productos.")

        return False

    return True


def mostrarNegocio():
    print("===============================================================")
    print("                       ACCESORIOS MASHIAJ")
    print("                     Tu perfumeria preferida")
    print("===============================================================")


def mostrarMenu():
    print("\n                      MENU DE PERFUMES\n")
    print("+--------+------------------------------------------+------------+")
    print(f"| {"Opcion":<6} | {"Perfume":<40} | {"Precio RD$":>10} |")
    print("+--------+------------------------------------------+------------+")

    for i in range(1, datos.totalProductos + 1):
        print(f"| {i:<6} | {obtenerPerfume(i):<40} | {obtenerPrecio(i):>10.2f} |")

    print("+--------+------------------------------------------+------------+")
    print("0. Finalizar compra")


def obtenerPerfume(opcion):
    if (opcion >= 1) and (opcion <= datos.totalProductos):
        return datos.nombresPerfumes[opcion - 1]

    return "Perfume no encontrado"


def obtenerPrecio(opcion):
    if (opcion >= 1) and (opcion <= datos.totalProductos):
        return datos.preciosPerfumes[opcion - 1]

    return 0
