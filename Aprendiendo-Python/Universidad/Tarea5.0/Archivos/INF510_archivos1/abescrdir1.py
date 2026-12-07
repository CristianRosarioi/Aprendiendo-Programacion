# Sigue los datos desde el mensaje «> Escritura directa sobre registros en el archivo ced.bi» hasta «> OTRO REGISTRO A ESCRIBIR ?, S/N».
import sys
import struct
from dataclasses import dataclass


@dataclass
class Cedulado:
    cedula: int = 0
    nombre: str = ""
    apellido: str = ""
    sexo: str = ""


def main():
    lecturaCorrecta = True

    print(
        f"\n\n=> Escritura directa sobre registros en el archivo ced.bin \n\n\n=> El Tamano del registro es {72} bytes\n\n", end="", flush=True)

    flujo = None

    flujo = abrir_binario("ced.bin", "r+")

    if flujo is None:
        print("\n=> El archivo no se pudo abrir, termina ejecucion\n\n ",
              end="", flush=True)

        raise SystemExit(1)

    longarchivo = 0

    # OBTENEMOS LA LONGITUD ACTUAL DEL ARCHIVO
    flujo.seek(0, 2)

    # Posiciona el puntero al final
    # Otener la posicion actual del puntero de archivo
    # La cual es la longitud del archivo hasta ese momento
    longarchivo = flujo.tell()
    print(f"\n\n=> El  tamano ACTUAL del archivo ES DE : {longarchivo} bytes")
    c = Cedulado()

    respuesta = ""
    numreg = 0

    while True:
        # Captura de la cedula del registro a escribir
        print(
            f"\n\n=> El total actual de registros es de: {int(longarchivo / 72)}\n\n=> Entre el numero del registro a escribir: ", end="", flush=True)

        lecturaCorrecta = True

        try:
            numreg = int(leer_palabra())
        except (EOFError, StopIteration, ValueError):
            lecturaCorrecta = False

        # VERIFICACION DEL NUMERO DE REGISTRO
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
            print("\n\n=> El registro existe y se procede a capturar\n   los datos para su reescritura o modificacion =>\n\n", end="", flush=True)

        # Captura de los otros datos del registro
        print(" \n=> Entre la cedula del registro a escribir: ", end="", flush=True)

        lecturaCorrecta = True

        try:
            c.cedula = int(leer_palabra())
        except (EOFError, StopIteration, ValueError):
            lecturaCorrecta = False

        leer_caracter()
        print("    Nombre : ", end="", flush=True)
        c.nombre = leer_linea_consola()[:30 - 1]
        print("  Apellido : ", end="", flush=True)
        c.apellido = leer_linea_consola()[:30 - 1]
        print("    Sexo, M/F:  ", end="", flush=True)

        lecturaCorrecta = True

        try:
            c.sexo = leer_letra()
        except (EOFError, StopIteration, ValueError):
            lecturaCorrecta = False

        if not lecturaCorrecta:
            print("ERROR!!, pulse ENTER: ", end="", flush=True)

            raise SystemExit(1)

        # Posicionamiento del puntero de escritura
        flujo.seek(((numreg - 1) * 72), 0)

        # Escritura del registro
        escribirCedulado(flujo, c)
        print("\n\n=> OTRO REGISTRO A ESCRIBIR ?, S/N:  ", end="", flush=True)

        lecturaCorrecta = True

        try:
            respuesta = leer_letra()
        except (EOFError, StopIteration, ValueError):
            lecturaCorrecta = False

        if not ((respuesta == 'S') or (respuesta == 's')):
            break

    if flujo is not None:
        flujo.close()

    print("\n\n", end="", flush=True)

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


def abrir_binario(nombre, modo):
    try:
        return open(nombre, modo + "b")
    except OSError:
        return None


def escribirCedulado(archivo, dato):
    archivo.write(struct.pack("<Q30s30sc3x", dato.cedula, dato.nombre.encode(
        "utf-8"), dato.apellido.encode("utf-8"), dato.sexo.encode("utf-8")))


if __name__ == "__main__":
    raise SystemExit(main())
