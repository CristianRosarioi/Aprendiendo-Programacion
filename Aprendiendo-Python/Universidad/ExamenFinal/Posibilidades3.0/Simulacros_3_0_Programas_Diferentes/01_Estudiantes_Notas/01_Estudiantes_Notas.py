# SIMULACRO 01 - SISTEMA DE ESTUDIANTES Y CALIFICACIONES Programa independiente: registrar, consultar, listar y calcular promedios. Practica: struct, arreglos, funciones, switch, ciclos y fstream.
import sys
from dataclasses import dataclass


@dataclass
class Estudiante:
    matricula: str = ""
    nombre: str = ""
    nota1: float = 0.0
    nota2: float = 0.0
    nota3: float = 0.0


MAX = 50

estudiantes = [Estudiante() for _ in range(MAX)]

cantidad = 0


def promedio(e):
    return (e.nota1 + e.nota2 + e.nota3) / 3.0


def cargar():
    global cantidad
    archivo = abrir_r("estudiantes.txt")

    if archivo is None:
        return

    while True:
        condicion2 = cantidad < MAX

        if condicion2:
            lineaLeida1 = leer_linea(archivo)

            if lineaLeida1 is not None:
                estudiantes[cantidad].matricula = lineaLeida1

            condicion2 = lineaLeida1 is not None

        if not condicion2:
            break

        if estudiantes[cantidad].matricula == "":
            continue

        lineaLeida3 = leer_linea(archivo)

        if lineaLeida3 is not None:
            estudiantes[cantidad].nombre = lineaLeida3

        if lineaLeida3 is None:
            break

        datoValido4 = True

        try:
            estudiantes[cantidad].nota1 = float(palabra_archivo(archivo))
            estudiantes[cantidad].nota2 = float(palabra_archivo(archivo))
            estudiantes[cantidad].nota3 = float(palabra_archivo(archivo))
        except (ValueError, EOFError, StopIteration):
            datoValido4 = False

        if not datoValido4:
            break

        archivo.readline()

        cantidad += 1

    if archivo is not None:
        archivo.close()


def guardar():
    archivo = abrir_w("estudiantes.txt")

    if archivo is None:
        print("Error al guardar.\n", end="", flush=True)

        return

    for i in range(0, cantidad):
        archivo.write(f"{estudiantes[i].matricula}\n{estudiantes[i].nombre}\n")
        archivo.write(
            f"{estudiantes[i].nota1:.6g} {estudiantes[i].nota2:.6g} {estudiantes[i].nota3:.6g}\n")

    if archivo is not None:
        archivo.close()


def registrar():
    global cantidad

    if cantidad == MAX:
        print("No hay espacio para mas estudiantes.\n", end="", flush=True)

        return

    e = Estudiante()
    descartar_linea()
    print("Matricula: ", end="", flush=True)
    e.matricula = leer_linea_consola()

    for i in range(0, cantidad):
        if estudiantes[i].matricula == e.matricula:
            print("Matricula ya registrada.\n", end="", flush=True)

            return

    print("Nombre completo: ", end="", flush=True)
    e.nombre = leer_linea_consola()
    print("Nota 1 (0-100): ", end="", flush=True)
    e.nota1 = float(leer_palabra())
    print("Nota 2 (0-100): ", end="", flush=True)
    e.nota2 = float(leer_palabra())
    print("Nota 3 (0-100): ", end="", flush=True)
    e.nota3 = float(leer_palabra())

    if (((((e.nota1 < 0) or (e.nota1 > 100)) or (e.nota2 < 0)) or (e.nota2 > 100)) or (e.nota3 < 0)) or (e.nota3 > 100):
        print("Notas fuera de rango.\n", end="", flush=True)

        return

    estudiantes[cantidad] = e
    cantidad += 1

    guardar()
    print("Estudiante registrado.\n", end="", flush=True)


def mostrarUno(e):
    print(f"{e.matricula} | {e.nombre} | Promedio: {promedio(e):.2f}",
          end="", flush=True)

    if promedio(e) >= 70:
        print(" | Aprobado\n", end="", flush=True)
    else:
        print(" | Reprobado\n", end="", flush=True)


def listar():
    if cantidad == 0:
        print("No hay estudiantes.\n", end="", flush=True)

        return

    for i in range(0, cantidad):
        mostrarUno(estudiantes[i])


def buscar():
    matricula = ""

    descartar_linea()
    print("Matricula a consultar: ", end="", flush=True)
    matricula = leer_linea_consola()

    for i in range(0, cantidad):
        if estudiantes[i].matricula == matricula:
            mostrarUno(estudiantes[i])

            return

    print("Estudiante no encontrado.\n", end="", flush=True)


def promedioGrupo():
    if cantidad == 0:
        print("No hay estudiantes.\n", end="", flush=True)

        return

    suma = 0

    for i in range(0, cantidad):
        suma += promedio(estudiantes[i])

    print(f"Promedio del grupo: {suma / cantidad:.2f}")


def main():
    cargar()

    opcion = 0

    while True:
        print("\n=== CONTROL DE ESTUDIANTES ===\n1. Registrar\n2. Listar\n3. Buscar matricula\n4. Promedio del grupo\n0. Salir\nOpcion: ", end="", flush=True)
        opcion = int(leer_palabra())

        if opcion == 1:
            registrar()
        elif opcion == 2:
            listar()
        elif opcion == 3:
            buscar()
        elif opcion == 4:
            promedioGrupo()
        elif opcion == 0:
            print("Fin del programa.\n", end="", flush=True)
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
