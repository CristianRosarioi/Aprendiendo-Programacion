# Sigue los datos desde el mensaje «Entre edad».
import sys


def main():
    edades = []

    # vector<int> edades(4);
    # vector<int> edades(4, -9);
    edad = 0
    cont = 1

    while True:
        print(f"Entre edad {cont}: ", end="", flush=True)

        cont += 1

        edad = int(leer_palabra())

        if edad == 0:
            break

        edades.append(edad)

    for i in range(0, len(edades)):
        print(f"{edades[i]}")

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
