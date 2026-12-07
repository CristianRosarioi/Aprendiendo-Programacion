# Sigue consultarUsuario en el programa y observa la salida «Introduzca su Usuario».
def main():
    Usuario = ""
    Clave = ""

    print("\nIntroduzca su Usuario: ", end="", flush=True)
    Usuario = input()
    print("Introduzca su Clave: ", end="", flush=True)
    Clave = input()

    # Consultar los datos en el archivo
    consultarUsuario(Usuario, Clave)

    return 0


def consultarUsuario(Usuario, Clave):
    # Abrir el archivo para lectura
    archivo = abrir_r("USUARIO.txt")

    if archivo is None:
        print("Error al abrir el archivo USUARIO.txt")

        return

    usuarioGuardado = ""
    claveGuardada = ""
    encontrado = False

    # Leer todos los usuarios del archivo
    while True:
        lineaLeida1 = leer_linea(archivo)

        if lineaLeida1 is not None:
            usuarioGuardado = lineaLeida1

        if lineaLeida1 is None:
            break

        # Ignorar las lineas vacias
        if usuarioGuardado != "":
            # Leer la clave del usuario
            lineaLeida2 = leer_linea(archivo)

            if lineaLeida2 is not None:
                claveGuardada = lineaLeida2

            if lineaLeida2 is None:
                break

            # Comparar usuario y clave
            if (Usuario == usuarioGuardado) and (Clave == claveGuardada):
                encontrado = True

                break

    # Mostrar el resultado
    if encontrado:
        print("\nSu acceso ha sido exitoso.")
    else:
        print("\nUsuario o clave incorrectos. Acceso denegado.")

    # Cerrar el archivo
    if archivo is not None:
        archivo.close()


def leer_linea(archivo):
    linea = archivo.readline() if archivo is not None else ""

    return linea.rstrip("\n") if linea else None


def abrir_r(nombre):
    try:
        return open(nombre, "r", encoding="utf-8")
    except OSError:
        return None


if __name__ == "__main__":
    raise SystemExit(main())
