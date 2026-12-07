# Sigue suma, suma, suma en el programa.
def main():
    print(f"{suma(3, 4)}")
    print(f"{sumaCuatro(8, 7, 92, 1)}")
    print(f"{sumaDecimal(3.2, 4.5):.6g}")

    return 0


def suma(a, b):
    return a + b


def sumaCuatro(a, b, c, d):
    return a + b + c + d


def sumaDecimal(a, b):
    return a + b


if __name__ == "__main__":
    raise SystemExit(main())
