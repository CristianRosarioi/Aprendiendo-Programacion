# Sigue suma, suma en el programa.
def main():
    print(f"{suma(4, 5)}")
    print(f"{sumaDecimal(3.5, 4.0):.6g}")

    return 0


def suma(a, b):
    return a + b


def sumaDecimal(a, b):
    return a + b


if __name__ == "__main__":
    raise SystemExit(main())
