# Sigue mayor en el programa y observa la salida «El mayor es».
def main():
    SIZE = 5
    numeros = [34, 23, 33, 66, 45]

    print(f"El mayor es {mayor(numeros, SIZE)}")

    return 0


def mayor(x, s):
    m = x[0]

    for i in range(0, s):
        if x[i] > m:
            m = x[i]

    return m


if __name__ == "__main__":
    raise SystemExit(main())
