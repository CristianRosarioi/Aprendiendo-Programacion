# Sigue los datos desde el mensaje «LECTURA DIRECTA DE ced.da» hasta «> OTRO REGISTRO A PROCESAR ?, S/N».
import sys
import struct
from dataclasses import dataclass


@dataclass
class Cedulado:
    cedula: int = 0
    nombre: str = ""
    apellido: str = ""
    sexo: str = ""


posicion = 0


def main():
    lecturaCorrecta = True

    print("\n LECTURA DIRECTA DE ced.dat")

    # Apertura del archivo para lectura
    Lectura = None

    Lectura = abrir_binario("ced.bin", "r")

    finLectura = False

    if Lectura is None:
        print("ERROR!, Archivo no existe, termina proceso, Pulse ENTER")

        raise SystemExit(1)

    longarchivo = 0

    Lectura.seek(0, 2)

    # Posiciona el puntero al final
    longarchivo = Lectura.tell()
    Lectura.seek(0, 0)

    # Reposiciona el puntero al principio
    print(
        f"\n\n=> El Tamano del archivo a leer es de: {longarchivo} bytes\n\n\n=> El total actual de registros es de: {int(longarchivo / 72)}")

    # Procesamiento de  lecturas
    respuesta = ""
    numreg = 0

    while True:
        # Captura del numero del registro a leer
        print(" \n\n=> Entre el numero del registro a leer: ", end="", flush=True)

        lecturaCorrecta = True

        try:
            numreg = int(leer_palabra())
        except (EOFError, StopIteration, ValueError):
            lecturaCorrecta = False

        # VERIFICACION DEL NUMERO DE REGISTRO O CEDULA
        if (numreg <= 0) or (not lecturaCorrecta):
            print("\n\n=> Error en el dato, Termina ejecucion!!\n\n\n=> Pulse una tecla... ",
                  end="", flush=True)
            print()

            raise SystemExit(1)
        elif numreg > int(longarchivo / 72):
            print("\n\n=> Error en el dato, Termina ejecucion!!\n\n\n=> Pulse una tecla... ",
                  end="", flush=True)
            print()

            raise SystemExit(1)
        else:
            pass

        # No hace nada (-_-)
        # Posicionamiento del puntero de lectura
        Lectura.seek((numreg - 1) * 72, 0)

        # Verificacion, lectura y visualizacion
        c = Cedulado()

        if int(Lectura.tell()) < longarchivo:
            # Lectura del registro
            registroLeido0 = leerCedulado(Lectura)

            finLectura = registroLeido0 is None

            if registroLeido0 is not None:
                c = registroLeido0

            # Visualizacion del registro
            print(
                f"\n  Cedula: {c.cedula}\n  Nombre: {c.nombre}\nApellido: {c.apellido}\n    Sexo: {c.sexo}")
        else:
            print("\nNo mas registro, voy a terminar", end="", flush=True)

            raise SystemExit(1)

        print("\n\n=> OTRO REGISTRO A PROCESAR ?, S/N:  ", end="", flush=True)

        lecturaCorrecta = True

        try:
            respuesta = leer_letra()
        except (EOFError, StopIteration, ValueError):
            lecturaCorrecta = False

        if not (((not (finLectura)) and (respuesta == 'S')) or (respuesta == 's')):
            break

    if Lectura is not None:
        Lectura.close()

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


def abrir_binario(nombre, modo):
    try:
        return open(nombre, modo + "b")
    except OSError:
        return None


def leerCedulado(archivo):
    bloque = archivo.read(72) if archivo is not None else b""

    if len(bloque) != 72:
        return None

    dato = Cedulado()
    campos = struct.unpack("<Q30s30sc3x", bloque)

    dato.cedula = campos[0]

    dato.nombre = campos[1].split(
        b"\0", 1)[0].decode("utf-8", errors="replace")
    dato.apellido = campos[2].split(
        b"\0", 1)[0].decode("utf-8", errors="replace")
    dato.sexo = campos[3].split(b"\0", 1)[0].decode("utf-8", errors="replace")

    return dato


if __name__ == "__main__":
    raise SystemExit(main())
