# Sigue los datos desde el mensaje «INTRODUZCA LOS SIGUIENTES DATOS» hasta «Su nombre».
def main():
    TAMANO = 20
    nombre = ""

    print("INTRODUZCA LOS SIGUIENTES DATOS\n")
    print("Nombre  : ", end="", flush=True)
    nombre = input()[:TAMANO - 1]
    print(f"\n\nSu nombre: {nombre}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
