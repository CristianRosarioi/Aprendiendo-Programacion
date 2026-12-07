# Sigue suma en el programa.
def suma(psuma, num1, num2):
    psuma[0] = num1 + num2


def main():
    x = [0.0]
    y = 1.23
    z = 2.34

    suma(x, y, z)
    print(f"\nLA SUMA ES: {x[0]:.6g}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
