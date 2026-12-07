# Sigue los datos desde el mensaje «Uso: <numero> + <numero>».
import sys


def main():
    CANT_ARGS_PERMITIDOS = 4
    SUMA = "+"
    num1 = 0
    num2 = 0

    if (len(sys.argv) == CANT_ARGS_PERMITIDOS) and (sys.argv[2] == SUMA):
        num1 = float(sys.argv[1])
        num2 = float(sys.argv[3])
        print(f"{num1 + num2:.6g}")
    else:
        print("Uso: <numero> + <numero>")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
