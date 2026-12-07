# SIMULACRO 15 - CONTROL SEMANAL DE ASISTENCIA Cinco alumnos, cinco dias, asistencia en matriz [5][5]. Practica: matrices, for anidados, funciones, switch y archivos.
import sys

ALUMNOS = 5
DIAS = 5
alumnos = ["Ana", "Luis", "Rosa", "Pedro", "Maria"]

asistencia = [[0] * DIAS for _ in range(ALUMNOS)]


def cargar():
    archivo = abrir_r("asistencia.txt")

    if archivo is None:
        return

    for i in range(0, ALUMNOS):
        for j in range(0, DIAS):
            datoValido1 = True

            try:
                asistencia[i][j] = int(palabra_archivo(archivo))
            except (ValueError, EOFError, StopIteration):
                datoValido1 = False

            if not datoValido1:
                asistencia[i][j] = 0

    if archivo is not None:
        archivo.close()


def guardar():
    archivo = abrir_w("asistencia.txt")

    if archivo is None:
        print("Error al guardar.\n", end="", flush=True)

        return

    for i in range(0, ALUMNOS):
        for j in range(0, DIAS):
            archivo.write(f"{asistencia[i][j]} ")

        archivo.write("\n")

    if archivo is not None:
        archivo.close()


def mostrar():
    print(f"{"Alumno":<13}L M X J V | Total\n", end="", flush=True)

    for i in range(0, ALUMNOS):
        total = 0

        print(f"{alumnos[i]:<13}", end="", flush=True)

        for j in range(0, DIAS):
            print(f"{asistencia[i][j]} ", end="", flush=True)

            total += asistencia[i][j]

        print(f"| {total}/5\n", end="", flush=True)


def registrarDia():
    dia = 0

    print("Dia (1=Lunes ... 5=Viernes): ", end="", flush=True)
    dia = int(leer_palabra())

    if (dia < 1) or (dia > DIAS):
        print("Dia invalido.\n", end="", flush=True)

        return

    dia -= 1

    for i in range(0, ALUMNOS):
        valor = 0

        print(f"{alumnos[i]} asistio? (1=Si, 0=No): ", end="", flush=True)
        valor = int(leer_palabra())

        while (valor != 0) and (valor != 1):
            print("Introduzca 1 o 0: ", end="", flush=True)
            valor = int(leer_palabra())

        asistencia[i][dia] = valor

    guardar()
    print("Asistencia del dia guardada.\n", end="", flush=True)


def reporteDia():
    dia = 0
    presentes = 0

    print("Dia (1-5): ", end="", flush=True)
    dia = int(leer_palabra())

    if (dia < 1) or (dia > DIAS):
        print("Dia invalido.\n", end="", flush=True)

        return

    for i in range(0, ALUMNOS):
        presentes += asistencia[i][dia - 1]

    print(f"Presentes: {presentes} | Ausentes: {ALUMNOS - presentes}")


def main():
    cargar()

    opcion = 0

    while True:
        print("\n=== ASISTENCIA ===\n1. Registrar dia\n2. Ver tabla semanal\n3. Resumen de dia\n0. Salir\nOpcion: ", end="", flush=True)
        opcion = int(leer_palabra())

        if opcion == 1:
            registrarDia()
        elif opcion == 2:
            mostrar()
        elif opcion == 3:
            reporteDia()
        elif opcion == 0:
            pass
        else:
            print("Opcion invalida.\n", end="", flush=True)

        if opcion == 0:
            break

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())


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
