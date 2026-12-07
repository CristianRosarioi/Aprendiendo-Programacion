# Sigue los datos desde el mensaje «> ESCRITURA DE REGISTROS EN EL ARCHIVO BINARIO ced.bi» hasta «¿ OTRO REGISTRO A PROCESAR ? S/N».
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
    respuesta = ""

    print(
        f"\n\n=> ESCRITURA DE REGISTROS EN EL ARCHIVO BINARIO ced.bin \n\n=> El Tamano del registro es {72} bytes ")

    Escritura = None

    Escritura = abrir_binario("ced.bin", "w")

    # Se crea el archivo vacio y abierto para escritura
    if Escritura is None:
        print("\n=> ERROR !, Archivo no exite, termina el proceso\n\n=> Pulse una tecla para continuar... ", end="", flush=True)
        print("\n\n", end="", flush=True)

        raise SystemExit(1)
    else:
        # Procedemos a capturar los datos y a escribirlos
        c1 = Cedulado()

        while True:
            # CAPTURA POR TECLADO DE LOS DATOS DE CADA REGISTRO
            print("\nCEDULA: ", end="", flush=True)
            c1.cedula = int(leer_palabra())
            print("\nNOMBRE: ", end="", flush=True)
            leer_caracter()
            c1.nombre = leer_linea_consola()[:30 - 1]
            print("\nAPELLIDO: ", end="", flush=True)
            c1.apellido = leer_linea_consola()[:30 - 1]
            print("\nSEXO [M/F]:  ", end="", flush=True)
            c1.sexo = leer_letra()

            # ESCRIBIMOS EN EL ARCHIVO EL REGISTRO CAPTURADO
            escribirCedulado(Escritura, c1)
            print("\n\n ¿ OTRO REGISTRO A PROCESAR ? S/N:  ", end="", flush=True)
            respuesta = leer_letra()

            if not ((respuesta == 'S') or (respuesta == 's')):
                break

    # Fin del bloque de captura/escritura
    if Escritura is not None:
        Escritura.close()

    # cierra el flujo de escritura.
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
