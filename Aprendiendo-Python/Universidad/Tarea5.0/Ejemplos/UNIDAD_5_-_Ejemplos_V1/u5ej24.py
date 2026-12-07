# Sigue los datos desde el mensaje «Direccion argv» hasta «Argumento [».
import sys


def main():
    print(f"Direccion argv: sys.argv[{0}]\n")

    for i in range(0, len(sys.argv)):
        print(f"Argumento [{i}] (sys.argv[{i}]): {sys.argv[i]}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
