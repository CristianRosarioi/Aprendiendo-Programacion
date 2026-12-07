# Sigue validarDueno, quitarEspacios, cargarVentas, mostrarMenu, mostrarCuadre en el programa y observa la salida «Seleccione una opcio».
import sys
from dataclasses import dataclass


@dataclass
class Venta:
    recibo: int = 0
    usuario: str = ""
    cliente: str = ""
    fecha: str = ""
    total: float = 0.0


MAX_VENTAS = 1000

ventas = [Venta() for _ in range(MAX_VENTAS)]

totalVentas = 0


def main():
    opcion = 0
    fecha = ""

    # Verificar que sea el dueno
    if not validarDueno():
        return 0

    # Leer las ventas guardadas
    if not cargarVentas():
        return 0

    while True:
        mostrarMenu()
        print("\nSeleccione una opcion: ", end="", flush=True)
        opcion = int(leer_palabra())

        while (opcion < 0) or (opcion > 2):
            print("Opcion invalida. Seleccione del 0 al 2: ", end="", flush=True)
            opcion = int(leer_palabra())

        if opcion == 1:
            # Mostrar todas las ventas
            mostrarCuadre("")
        elif opcion == 2:
            # Consultar ventas de una fecha
            descartar_linea()
            print("\nIntroduzca la fecha (dd/mm/aaaa): ", end="", flush=True)
            fecha = leer_linea_consola()
            mostrarCuadre(fecha)

        if opcion == 0:
            break

    print("\nPrograma finalizado.")

    return 0


def validarDueno():
    usuario = ""
    clave = ""
    usuarioGuardado = ""
    claveGuardada = ""
    perfilGuardado = ""

    print("\n======= ACCESO DEL DUENO =======")
    print("Usuario: ", end="", flush=True)
    usuario = leer_linea_consola()
    print("Clave: ", end="", flush=True)
    clave = leer_linea_consola()
    archivo = abrir_r("usuarios.txt")

    if archivo is None:
        print("Error al abrir usuarios.txt")

        return False

    # Recorrer los usuarios registrados
    while True:
        lineaLeida1 = leer_linea(archivo)

        if lineaLeida1 is not None:
            usuarioGuardado = lineaLeida1

        if lineaLeida1 is None:
            break

        if usuarioGuardado != "":
            lineaLeida2 = leer_linea(archivo)

            if lineaLeida2 is not None:
                claveGuardada = lineaLeida2

            if lineaLeida2 is None:
                break

            # Leer el perfil del usuario
            lineaLeida3 = leer_linea(archivo)

            if lineaLeida3 is not None:
                perfilGuardado = lineaLeida3

            if lineaLeida3 is None:
                perfilGuardado = ""

            # Usuarios antiguos sin perfil
            if perfilGuardado == "":
                perfilGuardado = "Vendedor"

            # Comprobar usuario y contrasena
            if (usuario == usuarioGuardado) and (clave == claveGuardada):
                if archivo is not None:
                    archivo.close()

                # Comprobar que sea el dueno
                if perfilGuardado == "Dueno":
                    print("\nAcceso autorizado.")

                    return True
                else:
                    print("\nAcceso denegado.")
                    print("Solo el dueno puede consultar el cuadre.")

                    return False

    if archivo is not None:
        archivo.close()

    print("\nUsuario o clave incorrectos.")
    print("Acceso denegado.")

    return False


def quitarEspacios(texto):
    while (len(texto) > 0) and (texto[0] == ' '):
        texto = texto[:0] + texto[0 + 1:]

    while (len(texto) > 0) and (texto[len(texto) - 1] == ' '):
        texto = texto[:len(texto) - 1] + texto[len(texto) - 1 + 1:]

    return texto


def cargarVentas():
    global totalVentas
    archivo = abrir_r("ventas.txt")

    if archivo is None:
        print("Error al abrir ventas.txt")

        return False

    linea = ""

    # Saltar el encabezado y la linea separadora
    linea = (leer_linea(archivo) or "")
    linea = (leer_linea(archivo) or "")

    # Leer cada venta del archivo
    while True:
        lineaLeida4 = leer_linea(archivo)

        if lineaLeida4 is not None:
            linea = lineaLeida4

        if lineaLeida4 is None:
            break

        if linea == "":
            continue

        if totalVentas >= MAX_VENTAS:
            print("Se alcanzo el limite de ventas.")
            break

        # Las columnas siguen el formato de la etapa 6
        if len(linea) < 84:
            continue

        numero = int(linea[0:0 + 12])

        if numero <= 0:
            continue

        ventas[totalVentas].recibo = numero

        ventas[totalVentas].usuario = quitarEspacios(linea[12:12 + 27])
        ventas[totalVentas].cliente = quitarEspacios(linea[39:39 + 30])
        ventas[totalVentas].fecha = quitarEspacios(linea[69:69 + 14])
        ventas[totalVentas].total = float(linea[83:])

        totalVentas += 1

    if archivo is not None:
        archivo.close()

    return True


def mostrarMenu():
    print("\n====================================")
    print("       ACCESORIOS MASHIAJ")
    print("         CUADRE DE VENTAS")
    print("====================================")
    print("1. Cuadre general de ventas")
    print("2. Cuadre de ventas por fecha")
    print("0. Salir")


def mostrarCuadre(fechaFiltro):
    totalGeneral = 0
    cantidadGeneral = 0

    print("\n=====================================================")
    print("             REPORTE DE VENTAS")
    print("=====================================================")

    if fechaFiltro == "":
        print("Periodo: Todas las fechas")
    else:
        print(f"Fecha consultada: {fechaFiltro}")

    # Recorrer todos los usuarios registrados en las ventas
    for i in range(0, totalVentas):
        # Filtrar por fecha si se selecciono una
        if (fechaFiltro != "") and (ventas[i].fecha != fechaFiltro):
            continue

        # Evitar mostrar dos veces el mismo usuario
        repetido = False

        for j in range(0, i):
            if (ventas[j].usuario == ventas[i].usuario) and ((fechaFiltro == "") or (ventas[j].fecha == fechaFiltro)):
                repetido = True

                break

        if repetido:
            continue

        totalUsuario = 0
        cantidadUsuario = 0

        print("\n-----------------------------------------------------")
        print(f"VENDEDOR: {ventas[i].usuario}")
        print("-----------------------------------------------------")
        print(f"{"Recibo":<10}{"Cliente":<25}{"Fecha":<14}{"Total":>12}")
        print("-----------------------------------------------------")

        # Buscar todas las ventas de este usuario
        for j in range(0, totalVentas):
            if (ventas[j].usuario == ventas[i].usuario) and ((fechaFiltro == "") or (ventas[j].fecha == fechaFiltro)):
                print(
                    f"{ventas[j].recibo:<10}{ventas[j].cliente:<25}{ventas[j].fecha:<14}{ventas[j].total:>12.2f}")

                totalUsuario += ventas[j].total
                cantidadUsuario += 1

        print("-----------------------------------------------------")
        print(f"Cantidad de ventas: {cantidadUsuario}")
        print(f"TOTAL DEL VENDEDOR: RD$ {totalUsuario:.2f}")

        # Acumular resultados generales
        totalGeneral += totalUsuario
        cantidadGeneral += cantidadUsuario

    # Mostrar resultado final
    print("\n=====================================================")
    print("            CUADRE GENERAL")
    print("=====================================================")
    print(f"Total de ventas realizadas: {cantidadGeneral}")
    print(f"TOTAL GENERAL RECAUDADO: RD$ {totalGeneral:.2f}")
    print("=====================================================")

    if cantidadGeneral == 0:
        print("No se encontraron ventas para esta consulta.")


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


if __name__ == "__main__":
    raise SystemExit(main())
