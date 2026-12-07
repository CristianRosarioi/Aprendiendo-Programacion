# Sigue print en el programa.
def main():
    comidas = []
    v = 0

    comidas.append("Pincho de Camarones")
    comidas.append("Chuleta Fresca a la Parrilla")
    comidas.append("Fabada")
    comidas.append("Paella Marinera")
    comidas.append("Vino Pinot Noir")
    comidas.append("Vino Late Harvest")

    v = 0

    while v != len(comidas):
        print(f"{comidas[v]}")

        v += 1

    v = 0

    # cout << endl << *(v + 2) << endl << endl;
    del comidas[v + 2]
    mostrar(comidas)
    print(f"\n\n{len(comidas)}")
    comidas.clear()
    print(f"\n\n{len(comidas)}")

    return 0


def mostrar(arr):
    for i in range(0, len(arr)):
        print(f"{arr[i]}")


if __name__ == "__main__":
    raise SystemExit(main())
