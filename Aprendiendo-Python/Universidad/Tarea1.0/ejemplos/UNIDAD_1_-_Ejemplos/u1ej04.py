# Sigue los datos desde el mensaje «Introduzca su nombre completo» hasta «Su nombre completo es».
def main():
    nombre = ""

    print("Introduzca su nombre completo: ", end="", flush=True)
    nombre = input()
    print(f"\n\nSu nombre completo es: {nombre}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
