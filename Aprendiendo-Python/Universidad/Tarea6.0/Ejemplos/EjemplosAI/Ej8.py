# Sigue los datos desde el mensaje «Valor almacenado» hasta «Nuevo valor».
def main():
    numero = []

    # Reservar memoria dinamicamente
    numero = [0] * (1)

    # Guardar un valor en esa memoria
    numero[0] = 100

    print(f"Valor almacenado: {numero[0]}")

    # Modificar el valor
    numero[0] = 250

    print(f"Nuevo valor: {numero[0]}")

    # Liberar la memoria
    # La memoria se libera cuando el arreglo deja de tener referencias.
    numero = []

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
