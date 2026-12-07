# Sigue los datos desde el mensaje «INTRODUZCA LOS SIGUIENTES DATOS» hasta «Su nombre completo es».
import sys


def main():
    nombre = ""
    apellido = ""

    print("INTRODUZCA LOS SIGUIENTES DATOS\n")
    print("Nombre  : ", end="", flush=True)
    nombre = leer_palabra()
    print("Apellido: ", end="", flush=True)
    apellido = leer_palabra()
    print(f"\n\nSu nombre completo es: {nombre} {apellido}")

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
