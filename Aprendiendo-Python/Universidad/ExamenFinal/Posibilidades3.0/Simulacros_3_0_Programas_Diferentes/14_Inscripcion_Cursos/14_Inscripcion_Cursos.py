# SIMULACRO 14 - SISTEMA DE INSCRIPCION A CURSOS Cursos con cupos limitados, inscribir estudiantes y consultar inscritos. Practica: arreglos de struct, funciones, switch, ciclos y archivos.
import sys
from dataclasses import dataclass


@dataclass
class Curso:
    nombre: str = ""
    cupo: int = 0
    inscritos: int = 0


@dataclass
class Inscripcion:
    matricula: str = ""
    estudiante: str = ""
    curso: int = 0


CURSOS = 4
MAX_INSCRITOS = 60

cursos = [Curso() for _ in range(CURSOS)]
registro = [Inscripcion() for _ in range(MAX_INSCRITOS)]

cantidad = 0


def iniciar():
    cursos[0].nombre = "Programacion I"
    cursos[0].cupo = 3
    cursos[0].inscritos = 0
    cursos[1].nombre = "Matematica I"
    cursos[1].cupo = 4
    cursos[1].inscritos = 0
    cursos[2].nombre = "Fisica I"
    cursos[2].cupo = 3
    cursos[2].inscritos = 0
    cursos[3].nombre = "Ingles I"
    cursos[3].cupo = 4
    cursos[3].inscritos = 0


def cargar():
    global cantidad
    archivo = abrir_r("inscripciones.txt")

    if archivo is None:
        return

    r = Inscripcion()

    while True:
        condicion2 = cantidad < MAX_INSCRITOS

        if condicion2:
            lineaLeida1 = leer_linea(archivo)

            if lineaLeida1 is not None:
                r.matricula = lineaLeida1

            condicion2 = lineaLeida1 is not None

        if not condicion2:
            break

        if r.matricula == "":
            continue

        lineaLeida3 = leer_linea(archivo)

        if lineaLeida3 is not None:
            r.estudiante = lineaLeida3

        if lineaLeida3 is None:
            break

        datoValido4 = True

        try:
            r.curso = int(palabra_archivo(archivo))
        except (ValueError, EOFError, StopIteration):
            datoValido4 = False

        if not datoValido4:
            break

        archivo.readline()

        if ((r.curso < 0) or (r.curso >= CURSOS)) or (cursos[r.curso].inscritos >= cursos[r.curso].cupo):
            continue

        registro[cantidad] = r
        cantidad += 1
        cursos[r.curso].inscritos += 1

    if archivo is not None:
        archivo.close()


def guardar():
    archivo = abrir_w("inscripciones.txt")

    if archivo is None:
        print("Error al guardar.\n", end="", flush=True)

        return

    for i in range(0, cantidad):
        archivo.write(
            f"{registro[i].matricula}\n{registro[i].estudiante}\n{registro[i].curso}\n")

    if archivo is not None:
        archivo.close()


def mostrarCursos():
    for i in range(0, CURSOS):
        print(
            f"{i + 1}. {cursos[i].nombre} | Disponibles: {cursos[i].cupo - cursos[i].inscritos}")


def inscribir():
    global cantidad

    if cantidad >= MAX_INSCRITOS:
        print("Limite general alcanzado.\n", end="", flush=True)

        return

    r = Inscripcion()
    descartar_linea()
    print("Matricula: ", end="", flush=True)
    r.matricula = leer_linea_consola()
    print("Nombre: ", end="", flush=True)
    r.estudiante = leer_linea_consola()
    mostrarCursos()
    print("Numero de curso: ", end="", flush=True)
    r.curso = int(leer_palabra())

    r.curso -= 1

    if (((r.matricula == "") or (r.estudiante == "")) or (r.curso < 0)) or (r.curso >= CURSOS):
        print("Datos invalidos.\n", end="", flush=True)

        return

    if cursos[r.curso].inscritos >= cursos[r.curso].cupo:
        print("Curso lleno.\n", end="", flush=True)

        return

    for i in range(0, cantidad):
        if (registro[i].matricula == r.matricula) and (registro[i].curso == r.curso):
            print("Ya inscrito en este curso.\n", end="", flush=True)

            return

    registro[cantidad] = r
    cantidad += 1
    cursos[r.curso].inscritos += 1

    guardar()
    print("Inscripcion completada.\n", end="", flush=True)


def consultar():
    matricula = ""

    descartar_linea()
    print("Matricula a consultar: ", end="", flush=True)
    matricula = leer_linea_consola()

    existe = False

    for i in range(0, cantidad):
        if registro[i].matricula == matricula:
            print(
                f"{registro[i].estudiante} | {cursos[registro[i].curso].nombre}")

            existe = True

    if not existe:
        print("Sin inscripciones.\n", end="", flush=True)


def retirar():
    global cantidad

    matricula = ""
    curso = 0

    descartar_linea()
    print("Matricula: ", end="", flush=True)
    matricula = leer_linea_consola()
    mostrarCursos()
    print("Numero de curso a retirar: ", end="", flush=True)
    curso = int(leer_palabra())

    curso -= 1

    for i in range(0, cantidad):
        if (registro[i].matricula == matricula) and (registro[i].curso == curso):
            cursos[curso].inscritos -= 1

            for j in range(i, cantidad - 1):
                registro[j] = registro[j + 1]

            cantidad -= 1

            guardar()
            print("Curso retirado.\n", end="", flush=True)

            return

    print("Inscripcion no encontrada.\n", end="", flush=True)


def main():
    iniciar()
    cargar()

    opcion = 0

    while True:
        print("\n=== INSCRIPCIONES ===\n1. Ver cursos\n2. Inscribir\n3. Consultar estudiante\n4. Retirar curso\n0. Salir\nOpcion: ", end="", flush=True)
        opcion = int(leer_palabra())

        if opcion == 1:
            mostrarCursos()
        elif opcion == 2:
            inscribir()
        elif opcion == 3:
            consultar()
        elif opcion == 4:
            retirar()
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
