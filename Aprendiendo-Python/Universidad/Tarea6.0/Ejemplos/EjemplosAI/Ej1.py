# Sigue los datos desde el mensaje «Valor de numero» hasta «Direccion de numero». Las ubicaciones se muestran como etiquetas de variable e índice.
def main():
    numero = [25]

    print(f"Valor de numero: {numero[0]}")
    print(f"Direccion de numero: numero[{0}]")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
