# Sigue los datos desde el mensaje «Soy mayor de edad» hasta «Fin del programa».
def main():
    edad = 13

    if edad >= 18:
        print("Soy mayor de edad.")

    print("Fin del programa.")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
