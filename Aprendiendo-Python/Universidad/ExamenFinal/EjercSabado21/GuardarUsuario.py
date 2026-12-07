# Sigue guardarUsuario en el programa y observa la salida «Introduzca su Usuario».
def main():
    Usuario = ""
    Clave = ""

    print("\nIntroduzca su Usuario: ", end="", flush=True)
    Usuario = input()
    print("Introduzca su Clave: ", end="", flush=True)
    Clave = input()
    guardarUsuario(Usuario, Clave)

    return 0


def guardarUsuario(Usuario, Clave):
    archivo = abrir_a("USUARIO.txt")
    archivo.write(f"{Usuario}\n")
    archivo.write(f"{Clave}\n\n")

    if archivo is not None:
        archivo.close()


def abrir_a(nombre):
    try:
        return open(nombre, "a", encoding="utf-8")
    except OSError:
        return None


if __name__ == "__main__":
    raise SystemExit(main())
