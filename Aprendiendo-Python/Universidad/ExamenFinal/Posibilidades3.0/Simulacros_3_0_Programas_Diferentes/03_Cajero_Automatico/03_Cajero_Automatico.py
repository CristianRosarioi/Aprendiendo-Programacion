# SIMULACRO 03 - CAJERO AUTOMATICO Programa distinto: inicio de sesion, saldo, depositos, retiros y transferencias. Practica: funciones, struct, arreglos, while, switch, fstream. Solo simulacion escolar: no guardar contrasenas reales en texto plano.
import sys
from dataclasses import dataclass


@dataclass
class Cuenta:
    usuario: str = ""
    clave: str = ""
    saldo: float = 0.0


MAX = 20

cuentas = [Cuenta() for _ in range(MAX)]

cantidad = 0


def cargar():
    global cantidad
    archivo = abrir_r("cuentas.txt")

    if archivo is None:
        # Cuentas ficticias para empezar el ejercicio
        cuentas[0].usuario = "ana"
        cuentas[0].clave = "1111"
        cuentas[0].saldo = 10000
        cuentas[1].usuario = "luis"
        cuentas[1].clave = "2222"
        cuentas[1].saldo = 5000
        cantidad = 2

        return

    while True:
        condicion2 = cantidad < MAX

        if condicion2:
            lineaLeida1 = leer_linea(archivo)

            if lineaLeida1 is not None:
                cuentas[cantidad].usuario = lineaLeida1

            condicion2 = lineaLeida1 is not None

        if not condicion2:
            break

        if cuentas[cantidad].usuario == "":
            continue

        lineaLeida3 = leer_linea(archivo)

        if lineaLeida3 is not None:
            cuentas[cantidad].clave = lineaLeida3

        if lineaLeida3 is None:
            break

        datoValido4 = True

        try:
            cuentas[cantidad].saldo = float(palabra_archivo(archivo))
        except (ValueError, EOFError, StopIteration):
            datoValido4 = False

        if not datoValido4:
            break

        archivo.readline()

        cantidad += 1

    if archivo is not None:
        archivo.close()


def guardar():
    archivo = abrir_w("cuentas.txt")

    if archivo is None:
        print("No se pudo guardar cuentas.txt\n", end="", flush=True)

        return

    for i in range(0, cantidad):
        archivo.write(
            f"{cuentas[i].usuario}\n{cuentas[i].clave}\n{cuentas[i].saldo:.6g}\n")

    if archivo is not None:
        archivo.close()


def iniciarSesion():
    usuario = ""
    clave = ""

    for intento in range(1, 3 + 1):
        print("Usuario: ", end="", flush=True)
        usuario = leer_palabra()
        print("Clave: ", end="", flush=True)
        clave = leer_palabra()

        for i in range(0, cantidad):
            if (cuentas[i].usuario == usuario) and (cuentas[i].clave == clave):
                return i

        print(
            f"Datos incorrectos. Intento {intento} de 3.\n", end="", flush=True)

    return -1


def depositar(i):
    monto = 0.0

    print("Monto a depositar: ", end="", flush=True)
    monto = float(leer_palabra())

    if monto <= 0:
        print("Monto invalido.\n", end="", flush=True)

        return

    cuentas[i].saldo += monto

    guardar()
    print("Deposito realizado.\n", end="", flush=True)


def retirar(i):
    monto = 0.0

    print("Monto a retirar: ", end="", flush=True)
    monto = float(leer_palabra())

    if (monto <= 0) or (monto > cuentas[i].saldo):
        print("Monto invalido o saldo insuficiente.\n", end="", flush=True)

        return

    cuentas[i].saldo -= monto

    guardar()
    print("Retiro realizado.\n", end="", flush=True)


def transferir(i):
    destinatario = ""
    monto = 0.0
    destino = -1

    print("Usuario destinatario: ", end="", flush=True)
    destinatario = leer_palabra()

    for j in range(0, cantidad):
        if cuentas[j].usuario == destinatario:
            destino = j

    if (destino == -1) or (destino == i):
        print("Destinatario invalido.\n", end="", flush=True)

        return

    print("Monto: ", end="", flush=True)
    monto = float(leer_palabra())

    if (monto <= 0) or (monto > cuentas[i].saldo):
        print("Saldo insuficiente o monto invalido.\n", end="", flush=True)

        return

    cuentas[i].saldo -= monto
    cuentas[destino].saldo += monto

    guardar()
    print("Transferencia realizada.\n", end="", flush=True)


def main():
    cargar()

    if cantidad == 0:
        print("No hay cuentas registradas.\n", end="", flush=True)

        return 0

    i = iniciarSesion()

    if i == -1:
        print("Acceso bloqueado.\n", end="", flush=True)

        return 0

    opcion = 0

    while True:
        print(
            f"\n=== CAJERO: {cuentas[i].usuario} ===\n1. Ver saldo\n2. Depositar\n3. Retirar\n4. Transferir\n0. Salir\nOpcion: ", end="", flush=True)
        opcion = int(leer_palabra())

        if opcion == 1:
            print(f"Saldo: RD$ {cuentas[i].saldo:.2f}")
        elif opcion == 2:
            depositar(i)
        elif opcion == 3:
            retirar(i)
        elif opcion == 4:
            transferir(i)
        elif opcion == 0:
            print("Sesion terminada.\n", end="", flush=True)
        else:
            print("Opcion incorrecta.\n", end="", flush=True)

        if opcion == 0:
            break

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())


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
