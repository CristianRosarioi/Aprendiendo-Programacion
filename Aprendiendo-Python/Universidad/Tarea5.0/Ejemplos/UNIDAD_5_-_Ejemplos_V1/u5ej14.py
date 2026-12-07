# Sigue cambia en el programa y observa la salida «En main()».
def main():
    numero = 5

    numero = cambia(numero)
    print(f"En main() = {numero}")

    return 0


def cambia(valor):
    valor += 8

    print(f"En cambia() = {valor}")

    return valor


if __name__ == "__main__":
    raise SystemExit(main())
