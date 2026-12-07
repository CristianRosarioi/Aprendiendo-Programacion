# SIMULACRO 05 - CALCULO DE NOMINA Registrar empleados, horas trabajadas, horas extra y pago neto. Practica: struct, arreglos, funciones, switch, calculos y archivos. Las tasas son supuestos del ejercicio, no reglas laborales oficiales.
import sys
from dataclasses import dataclass


@dataclass
class Empleado:
    codigo: str = ""
    nombre: str = ""
    tarifa: float = 0.0
    horas: float = 0.0


MAX = 50

empleados = [Empleado() for _ in range(MAX)]

cantidad = 0


def sueldoBruto(e):
    if e.horas <= 40:
        return e.horas * e.tarifa

    return 40 * e.tarifa + (e.horas - 40) * e.tarifa * 1.5


def descuento(e):
    return sueldoBruto(e) * 0.05


def sueldoNeto(e):
    return sueldoBruto(e) - descuento(e)


def cargar():
    global cantidad
    archivo = abrir_r("nomina.txt")

    if archivo is None:
        return

    while True:
        condicion2 = cantidad < MAX

        if condicion2:
            lineaLeida1 = leer_linea(archivo)

            if lineaLeida1 is not None:
                empleados[cantidad].codigo = lineaLeida1

            condicion2 = lineaLeida1 is not None

        if not condicion2:
            break

        if empleados[cantidad].codigo == "":
            continue

        lineaLeida3 = leer_linea(archivo)

        if lineaLeida3 is not None:
            empleados[cantidad].nombre = lineaLeida3

        if lineaLeida3 is None:
            break

        datoValido4 = True

        try:
            empleados[cantidad].tarifa = float(palabra_archivo(archivo))
            empleados[cantidad].horas = float(palabra_archivo(archivo))
        except (ValueError, EOFError, StopIteration):
            datoValido4 = False

        if not datoValido4:
            break

        archivo.readline()

        cantidad += 1

    if archivo is not None:
        archivo.close()


def guardar():
    archivo = abrir_w("nomina.txt")

    if archivo is None:
        print("Error al guardar.\n", end="", flush=True)

        return

    for i in range(0, cantidad):
        archivo.write(
            f"{empleados[i].codigo}\n{empleados[i].nombre}\n{empleados[i].tarifa:.6g} {empleados[i].horas:.6g}\n")

    if archivo is not None:
        archivo.close()


def registrar():
    global cantidad

    if cantidad == MAX:
        print("Limite alcanzado.\n", end="", flush=True)

        return

    e = Empleado()
    descartar_linea()
    print("Codigo: ", end="", flush=True)
    e.codigo = leer_linea_consola()
    print("Nombre: ", end="", flush=True)
    e.nombre = leer_linea_consola()
    print("Pago por hora: ", end="", flush=True)
    e.tarifa = float(leer_palabra())
    print("Horas de la semana: ", end="", flush=True)
    e.horas = float(leer_palabra())

    if (((e.codigo == "") or (e.nombre == "")) or (e.tarifa <= 0)) or (e.horas < 0):
        print("Datos invalidos.\n", end="", flush=True)

        return

    for i in range(0, cantidad):
        if empleados[i].codigo == e.codigo:
            print("Codigo repetido.\n", end="", flush=True)

            return

    empleados[cantidad] = e
    cantidad += 1

    guardar()
    print("Empleado agregado.\n", end="", flush=True)


def reporte():
    total = 0

    print(f"{"Empleado":<23}{"Bruto":>12}{"Descuento":>12}{"Neto":>12}")

    for i in range(0, cantidad):
        print(
            f"{empleados[i].nombre:<23}{sueldoBruto(empleados[i]):>12.2f}{descuento(empleados[i]):>12.2f}{sueldoNeto(empleados[i]):>12.2f}")
        total += sueldoNeto(empleados[i])

    print(f"TOTAL A PAGAR: RD$ {total:.2f}")


def actualizarHoras():
    codigo = ""

    descartar_linea()
    print("Codigo del empleado: ", end="", flush=True)
    codigo = leer_linea_consola()

    for i in range(0, cantidad):
        if empleados[i].codigo == codigo:
            horas = 0.0

            print("Nuevas horas: ", end="", flush=True)
            horas = float(leer_palabra())

            if horas < 0:
                print("Horas invalidas.\n", end="", flush=True)

                return

            empleados[i].horas = horas

            guardar()
            print("Horas actualizadas.\n", end="", flush=True)

            return

    print("No encontrado.\n", end="", flush=True)


def main():
    cargar()

    opcion = 0

    while True:
        print("\n=== NOMINA SEMANAL ===\n1. Registrar empleado\n2. Cambiar horas\n3. Ver nomina\n0. Salir\nOpcion: ", end="", flush=True)
        opcion = int(leer_palabra())

        if opcion == 1:
            registrar()
        elif opcion == 2:
            actualizarHoras()
        elif opcion == 3:
            reporte()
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
