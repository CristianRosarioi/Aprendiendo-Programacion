# Sigue mayuscula en el programa y observa la salida «Entre su nombre».
def main():
    nombre = ""

    while True:
        print("Entre su nombre: ", end="", flush=True)
        nombre = input()

        if nombre == "*":
            break

        print(f"Nombre leido: {mayuscula(nombre)}\n")

    return 0


def mayuscula(x):
    temp = ""

    for i in range(0, len(x)):
        temp += x[i].upper()

    return temp


if __name__ == "__main__":
    raise SystemExit(main())
