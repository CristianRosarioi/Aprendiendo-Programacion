# Práctica u4ej03: sigue los argumentos, los valores iniciales y el resultado del código.
def main():
    comida = "Guineito con Spaguetti"
    vIte = 0

    while vIte != len(comida):
        print(f"{comida[vIte]}")

        vIte += 1

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
