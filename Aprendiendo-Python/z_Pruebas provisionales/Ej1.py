# Sigue los datos desde el mensaje «Total de argumentos» hasta «Primer argumento pasado».
import sys


def main():
    print(f"Total de argumentos: {len(sys.argv)}")
    print(f"Nombre del programa: {sys.argv[0]}")

    if len(sys.argv) > 1:
        print(f"Primer argumento pasado: {sys.argv[1]}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
