# SIMULACRO 08 - AGENDA DE CITAS MEDICAS Agendar, buscar por paciente, listar y cancelar citas. Practica: struct, arrays, switch, funciones, getline y fstream. Ejercicio de almacenamiento; no incluye informacion clinica sensible.
import sys
from dataclasses import dataclass


@dataclass
class Cita:
    numero: int = 0
    paciente: str = ""
    medico: str = ""
    fecha: str = ""
    hora: str = ""


MAX = 60

citas = [Cita() for _ in range(MAX)]

cantidad = 0


def cargar():
    global cantidad
    archivo = abrir_r("citas.txt")

    if archivo is None:
        return

    while True:
        condicion2 = cantidad < MAX

        if condicion2:
            datoValido1 = True

            try:
                citas[cantidad].numero = int(palabra_archivo(archivo))
            except (ValueError, EOFError, StopIteration):
                datoValido1 = False

            condicion2 = datoValido1

        if not condicion2:
            break

        archivo.readline()
        lineaLeida3 = leer_linea(archivo)

        if lineaLeida3 is not None:
            citas[cantidad].paciente = lineaLeida3

        if lineaLeida3 is None:
            break

        lineaLeida4 = leer_linea(archivo)

        if lineaLeida4 is not None:
            citas[cantidad].medico = lineaLeida4

        if lineaLeida4 is None:
            break

        lineaLeida5 = leer_linea(archivo)

        if lineaLeida5 is not None:
            citas[cantidad].fecha = lineaLeida5

        if lineaLeida5 is None:
            break

        lineaLeida6 = leer_linea(archivo)

        if lineaLeida6 is not None:
            citas[cantidad].hora = lineaLeida6

        if lineaLeida6 is None:
            break

        cantidad += 1

    if archivo is not None:
        archivo.close()


def guardar():
    archivo = abrir_w("citas.txt")

    if archivo is None:
        print("Error al guardar.\n", end="", flush=True)

        return

    for i in range(0, cantidad):
        archivo.write(
            f"{citas[i].numero}\n{citas[i].paciente}\n{citas[i].medico}\n{citas[i].fecha}\n{citas[i].hora}\n")

    if archivo is not None:
        archivo.close()


def listar():
    if cantidad == 0:
        print("No hay citas.\n", end="", flush=True)

    for i in range(0, cantidad):
        print(
            f"#{citas[i].numero} | {citas[i].paciente} | Dr(a). {citas[i].medico} | {citas[i].fecha} {citas[i].hora}")


def agendar():
    global cantidad

    if cantidad == MAX:
        print("Agenda llena.\n", end="", flush=True)

        return

    c = Cita()

    mayor = 0

    for i in range(0, cantidad):
        if citas[i].numero > mayor:
            mayor = citas[i].numero

    c.numero = mayor + 1

    descartar_linea()
    print("Paciente: ", end="", flush=True)
    c.paciente = leer_linea_consola()
    print("Medico: ", end="", flush=True)
    c.medico = leer_linea_consola()
    print("Fecha (dd/mm/aaaa): ", end="", flush=True)
    c.fecha = leer_linea_consola()
    print("Hora (hh:mm): ", end="", flush=True)
    c.hora = leer_linea_consola()

    if (((c.paciente == "") or (c.medico == "")) or (c.fecha == "")) or (c.hora == ""):
        print("Datos incompletos.\n", end="", flush=True)

        return

    # Evita dos citas para el mismo medico en fecha y hora identicas.
    for i in range(0, cantidad):
        if ((citas[i].medico == c.medico) and (citas[i].fecha == c.fecha)) and (citas[i].hora == c.hora):
            print("Ese horario esta ocupado.\n", end="", flush=True)

            return

    citas[cantidad] = c
    cantidad += 1

    guardar()
    print(f"Cita #{c.numero} agendada.\n", end="", flush=True)


def buscar():
    nombre = ""

    descartar_linea()
    print("Nombre o parte: ", end="", flush=True)
    nombre = leer_linea_consola()

    encontrada = False

    for i in range(0, cantidad):
        if citas[i].paciente.find(nombre) != -1:
            print(
                f"Cita #{citas[i].numero} - {citas[i].paciente} - {citas[i].fecha} {citas[i].hora}")

            encontrada = True

    if not encontrada:
        print("Sin coincidencias.\n", end="", flush=True)


def cancelar():
    global cantidad

    numero = 0

    print("Numero de cita: ", end="", flush=True)
    numero = int(leer_palabra())

    for i in range(0, cantidad):
        if citas[i].numero == numero:
            for j in range(i, cantidad - 1):
                citas[j] = citas[j + 1]

            cantidad -= 1

            guardar()
            print("Cita cancelada.\n", end="", flush=True)

            return

    print("Cita inexistente.\n", end="", flush=True)


def main():
    cargar()

    opcion = 0

    while True:
        print("\n=== CITAS ===\n1. Agendar\n2. Listar\n3. Buscar paciente\n4. Cancelar\n0. Salir\nOpcion: ", end="", flush=True)
        opcion = int(leer_palabra())

        if opcion == 1:
            agendar()
        elif opcion == 2:
            listar()
        elif opcion == 3:
            buscar()
        elif opcion == 4:
            cancelar()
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
