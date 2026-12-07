# Sigue los datos desde el mensaje «Entre la palabra magica (en mayusculas)».
def main():
    palabra = ""
    PALABRA_MAGICA = "SESAMO"
    intentos = 0

    while True:
        print("Entre la palabra magica (en mayusculas): ", end="", flush=True)
        palabra = input()

        intentos += 1

        if palabra == PALABRA_MAGICA:
            break

    print(f"\nNecesitaste {intentos} para acertar la palabra magica.")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
