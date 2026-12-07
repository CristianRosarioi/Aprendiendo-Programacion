# Sigue los datos desde el mensaje «Valor original» hasta «Valor final».
def main():
    numero = [10]
    ptr = numero

    print(f"Valor original: {numero[0]}")

    ptr[0] = 50

    print(f"Nuevo valor: {numero[0]}")

    ptr[0] += 10

    print(f"Valor final: {numero[0]}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
