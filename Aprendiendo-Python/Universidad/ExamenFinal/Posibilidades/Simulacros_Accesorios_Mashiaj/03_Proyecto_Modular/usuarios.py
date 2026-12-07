# Lee las credenciales ficticias y conserva el usuario y perfil de la sesión.
import datos
from datos import abrir_r, leer_linea, leer_linea_consola


def validarUsuario():
    Usuario = ""
    Clave = ""
    usuarioGuardado = ""
    claveGuardada = ""
    perfilGuardado = ""

    print("\nIntroduzca su Usuario: ", end="", flush=True)
    Usuario = leer_linea_consola()
    print("Introduzca su Clave: ", end="", flush=True)
    Clave = leer_linea_consola()

    # Abrir el archivo para lectura
    archivo = abrir_r("usuarios.txt")

    if archivo is None:
        print("Error al abrir el archivo usuarios.txt")

        return False

    # Leer los registros separados por una linea vacia
    while True:
        lineaLeida5 = leer_linea(archivo)

        if lineaLeida5 is not None:
            usuarioGuardado = lineaLeida5

        if lineaLeida5 is None:
            break

        # Ignorar las lineas vacias entre registros
        if usuarioGuardado != "":
            lineaLeida6 = leer_linea(archivo)

            if lineaLeida6 is not None:
                claveGuardada = lineaLeida6

            if lineaLeida6 is None:
                break

            # Tercera linea: perfil. Los usuarios antiguos no la tienen.
            lineaLeida7 = leer_linea(archivo)

            if lineaLeida7 is not None:
                perfilGuardado = lineaLeida7

            if lineaLeida7 is None:
                perfilGuardado = ""

            if perfilGuardado == "":
                perfilGuardado = "Vendedor"

            # Comprobar que el usuario y su clave coincidan
            if (Usuario == usuarioGuardado) and (Clave == claveGuardada):
                datos.usuarioActivo = usuarioGuardado
                datos.perfilActivo = perfilGuardado

                if archivo is not None:
                    archivo.close()

                print("\nAcceso exitoso.")

                return True

    if archivo is not None:
        archivo.close()

    print("\nUsuario o clave incorrectos. Acceso denegado.")

    return False
