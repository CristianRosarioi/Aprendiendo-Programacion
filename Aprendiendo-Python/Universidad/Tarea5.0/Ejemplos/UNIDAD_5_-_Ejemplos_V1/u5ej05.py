# Sigue imprimeArreglo en el programa.
FILAS = 2
COLS = 2


def imprimeArreglo(filas, cols, num):
    for i in range(0, filas):
        for j in range(0, cols):
            print(f"{num[i][j]:>10}", end="", flush=True)

        print()


def main():
    numeros = [[1, 5], [2, 3]]

    imprimeArreglo(FILAS, COLS, numeros)

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
