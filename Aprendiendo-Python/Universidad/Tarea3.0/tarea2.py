# Sigue los datos desde el mensaje «Ingrese su nombre y apellido».
nombreCompleto = ""
letra = 0


def main():
    global letra
    print("Ingrese su nombre y apellido: ", end="", flush=True)
    nombreCompleto = input()

    letra = 0

    while letra != len(nombreCompleto):
        print(f"{nombreCompleto[letra]}")

        letra += 1

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
