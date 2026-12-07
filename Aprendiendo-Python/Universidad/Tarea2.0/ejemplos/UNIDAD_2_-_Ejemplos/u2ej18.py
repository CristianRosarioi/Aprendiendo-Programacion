# Sigue los datos desde el mensaje «Contador» hasta «Fin del programa».
def main():
    contador = 0
    LIMITE = 20
    contador += 1

    while contador <= LIMITE:
        if contador % 3 == 0:
            contador += 1

            continue

        print(f"Contador: {contador}")

        contador += 1

    print("Fin del programa.")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
