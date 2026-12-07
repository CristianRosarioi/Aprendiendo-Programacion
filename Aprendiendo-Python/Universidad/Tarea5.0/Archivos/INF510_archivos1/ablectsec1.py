# Sigue los datos desde el mensaje «LECTURA SECUENCIAL DE ARCHIVO BINARIO» hasta «Apellido».
import struct
from dataclasses import dataclass


@dataclass
class Cedulado:
    cedula: int = 0
    nombre: str = ""
    apellido: str = ""
    sexo: str = ""


def main():
    print("\n LECTURA SECUENCIAL DE ARCHIVO BINARIO\n\n", end="", flush=True)

    Lectura = None

    Lectura = abrir_binario("ced.bin", "r")

    finLectura = False

    if Lectura is None:
        print("\n=> ERROR !, Archivo no exite, termina el proceso\n\n=> Pulse una tecla para continuar... ", end="", flush=True)
        print("\n\n", end="", flush=True)

        raise SystemExit(1)
    else:
        # Procedemos a leer los datos y a visualizarlos
        c1 = Cedulado()
        registroLeido0 = leerCedulado(Lectura)

        finLectura = registroLeido0 is None

        if registroLeido0 is not None:
            c1 = registroLeido0

        # Lectura.read((char*)(&c1), sizeof(Cedulado));
        while not finLectura:
            # ESCRIBE A PANTALLA EL REGISTRO LEIDO
            print(f" Cedula No.: {c1.cedula}")
            print(f"     Nombre: {c1.nombre}")
            print(f"   Apellido: {c1.apellido}")
            print(f"       Sexo: {c1.sexo}")
            print("-------------------------------------")

            # LEE OTRO REGISTRO
            registroLeido1 = leerCedulado(Lectura)

            finLectura = registroLeido1 is None

            if registroLeido1 is not None:
                c1 = registroLeido1

            # Lectura.read((char*)(&c1), sizeof(Cedulado));
    # Fin del bloque de lectura/visualizacion
    if Lectura is not None:
        Lectura.close()

    return 0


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
