# Sigue los datos desde el mensaje «INICIO DE CAPTURA DE DATOS» hasta «Su nombre».
import sys


def main():
    TAMANO = 20
    nombre = ""
    pausa = ""

    print("INICIO DE CAPTURA DE DATOS\n\nPulse enter para comenzar",
          end="", flush=True)
    pausa = leer_caracter()
    print("\n\nNombre  : ", end="", flush=True)
    nombre = leer_linea_consola()[:TAMANO - 1]
    print(f"\n\nSu nombre: {nombre}")

    return 0


# Conserva el separador de la última palabra para los ejemplos que luego leen una línea.
pendiente = ""


def leer_caracter():
    global pendiente

    if pendiente:
        caracter, pendiente = pendiente, ""

        return caracter

    return sys.stdin.read(1)


def leer_linea_consola():
    inicial = leer_caracter()

    if inicial in ("", "\n"):
        return ""

    return inicial + sys.stdin.readline().rstrip("\n")


if __name__ == "__main__":
    raise SystemExit(main())
