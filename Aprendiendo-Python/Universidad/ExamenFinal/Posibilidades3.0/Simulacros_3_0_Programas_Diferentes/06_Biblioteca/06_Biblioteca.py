# SIMULACRO 06 - PRESTAMOS DE BIBLIOTECA Registrar libros, prestar ejemplares, devolverlos y buscar titulos. Practica: struct, arrays, funciones, switch, getline, fstream.
import sys
from dataclasses import dataclass


@dataclass
class Libro:
    codigo: str = ""
    titulo: str = ""
    autor: str = ""
    disponibles: int = 0
    prestados: int = 0


MAX = 40

libros = [Libro() for _ in range(MAX)]

cantidad = 0


def buscarCodigo(codigo):
    for i in range(0, cantidad):
        if libros[i].codigo == codigo:
            return i

    return -1


def cargar():
    global cantidad
    archivo = abrir_r("biblioteca.txt")

    if archivo is None:
        return

    while True:
        condicion2 = cantidad < MAX

        if condicion2:
            lineaLeida1 = leer_linea(archivo)

            if lineaLeida1 is not None:
                libros[cantidad].codigo = lineaLeida1

            condicion2 = lineaLeida1 is not None

        if not condicion2:
            break

        if libros[cantidad].codigo == "":
            continue

        lineaLeida3 = leer_linea(archivo)

        if lineaLeida3 is not None:
            libros[cantidad].titulo = lineaLeida3

        if lineaLeida3 is None:
            break

        lineaLeida4 = leer_linea(archivo)

        if lineaLeida4 is not None:
            libros[cantidad].autor = lineaLeida4

        if lineaLeida4 is None:
            break

        datoValido5 = True

        try:
            libros[cantidad].disponibles = int(palabra_archivo(archivo))
            libros[cantidad].prestados = int(palabra_archivo(archivo))
        except (ValueError, EOFError, StopIteration):
            datoValido5 = False

        if not datoValido5:
            break

        archivo.readline()

        cantidad += 1

    if archivo is not None:
        archivo.close()


def guardar():
    archivo = abrir_w("biblioteca.txt")

    if archivo is None:
        print("Error al guardar.\n", end="", flush=True)

        return

    for i in range(0, cantidad):
        archivo.write(
            f"{libros[i].codigo}\n{libros[i].titulo}\n{libros[i].autor}\n{libros[i].disponibles} {libros[i].prestados}\n")

    if archivo is not None:
        archivo.close()


def listar():
    for i in range(0, cantidad):
        print(f"{libros[i].codigo} | {libros[i].titulo} | {libros[i].autor} | Libres: {libros[i].disponibles} | Prestados: {libros[i].prestados}")

    if cantidad == 0:
        print("No hay libros.\n", end="", flush=True)


def registrar():
    global cantidad

    if cantidad == MAX:
        print("Catalogo lleno.\n", end="", flush=True)

        return

    libro = Libro()
    descartar_linea()
    print("Codigo: ", end="", flush=True)
    libro.codigo = leer_linea_consola()

    if (libro.codigo == "") or (buscarCodigo(libro.codigo) != -1):
        print("Codigo invalido o repetido.\n", end="", flush=True)

        return

    print("Titulo: ", end="", flush=True)
    libro.titulo = leer_linea_consola()
    print("Autor: ", end="", flush=True)
    libro.autor = leer_linea_consola()
    print("Ejemplares: ", end="", flush=True)
    libro.disponibles = int(leer_palabra())

    if (libro.titulo == "") or (libro.disponibles < 0):
        print("Datos invalidos.\n", end="", flush=True)

        return

    libro.prestados = 0
    libros[cantidad] = libro
    cantidad += 1

    guardar()
    print("Libro registrado.\n", end="", flush=True)


def movimiento(prestar):
    codigo = ""

    descartar_linea()
    print("Codigo: ", end="", flush=True)
    codigo = leer_linea_consola()
    i = buscarCodigo(codigo)

    if i == -1:
        print("Libro no encontrado.\n", end="", flush=True)

        return

    if prestar:
        if libros[i].disponibles == 0:
            print("Sin ejemplares disponibles.\n", end="", flush=True)

            return

        libros[i].disponibles -= 1
        libros[i].prestados += 1

        print("Prestamo registrado.\n", end="", flush=True)
    else:
        if libros[i].prestados == 0:
            print("No hay prestamos pendientes.\n", end="", flush=True)

            return

        libros[i].prestados -= 1
        libros[i].disponibles += 1

        print("Devolucion registrada.\n", end="", flush=True)

    guardar()


def buscarTitulo():
    texto = ""

    descartar_linea()
    print("Parte del titulo: ", end="", flush=True)
    texto = leer_linea_consola()

    hay = False

    for i in range(0, cantidad):
        if libros[i].titulo.find(texto) != -1:
            print(
                f"{libros[i].codigo} - {libros[i].titulo} ({libros[i].disponibles} libres)\n", end="", flush=True)

            hay = True

    if not hay:
        print("Sin resultados.\n", end="", flush=True)


def main():
    cargar()

    opcion = 0

    while True:
        print("\n=== BIBLIOTECA ===\n1. Registrar libro\n2. Listar\n3. Prestar\n4. Devolver\n5. Buscar titulo\n0. Salir\nOpcion: ", end="", flush=True)
        opcion = int(leer_palabra())

        if opcion == 1:
            registrar()
        elif opcion == 2:
            listar()
        elif opcion == 3:
            movimiento(True)
        elif opcion == 4:
            movimiento(False)
        elif opcion == 5:
            buscarTitulo()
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
