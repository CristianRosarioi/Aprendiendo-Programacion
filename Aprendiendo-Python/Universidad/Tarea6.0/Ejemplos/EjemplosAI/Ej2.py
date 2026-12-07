# Sigue los datos desde el mensaje «Direccion de edad» hasta «Valor apuntado por ptr». Las ubicaciones se muestran como etiquetas de variable e índice.
def main():
    edad = [20]
    ptr = edad

    print(f"Edad: {edad[0]}")
    print(f"Direccion de edad: edad[{0}]")
    print(f"Contenido de ptr: edad[{0}]")
    print(f"Valor apuntado por ptr: {ptr[0]}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
