# Sigue los datos desde el mensaje «El valor de x es» hasta «Ahora el valor de x es».
def main():
    x = [25]
    ptr = []
    ptr = x

    print(
        f"El valor de x es: {x[0]}\nLa direccion de memoria de x es: x[{0}]\nEl valor al que apunta ptr es: {ptr[0]}")

    ptr[0] = 1974

    print(
        f"\nAhora el valor de x es: {x[0]}\nEl valor al que apunta ptr es: {ptr[0]}\nY la direccion es: x[{0}]")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
