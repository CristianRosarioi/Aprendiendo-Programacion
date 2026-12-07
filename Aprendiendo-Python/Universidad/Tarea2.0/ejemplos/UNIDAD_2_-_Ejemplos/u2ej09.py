# Sigue los datos desde el mensaje «contador».
def main():
    contador = 10

    while contador > 0:
        print(f"contador = {contador}")

        contador -= 1

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
