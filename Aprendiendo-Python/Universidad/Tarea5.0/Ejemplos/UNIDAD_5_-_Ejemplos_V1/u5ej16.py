# Sigue suma, suma en el programa.
def main():
    arreglo = [23, 4, 56, 1, -9]

    print(f"{suma(4, 5)}")
    print(f"{sumaArreglo(arreglo, 5)}")

    return 0


def suma(a, b):
    return a + b


def sumaArreglo(arr, cantidad):
    total = 0

    for i in range(0, cantidad):
        total += arr[i]

    return total


if __name__ == "__main__":
    raise SystemExit(main())
