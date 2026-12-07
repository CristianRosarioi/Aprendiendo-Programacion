# Amplía la colección conservando los cinco valores y rellenando los cinco nuevos con cero. El ciclo del original deja esas posiciones sin inicializar.
def main():
    arreglo = [23, 45, 98, 78, 69]

    arr = redim(arreglo, 5, 5)
    mostrar(arr, 10)

    return 0


def redim(arr, longitud, more):
    new_array = [0.0] * (longitud + more)

    for i in range(0, longitud):
        new_array[i] = arr[i]

    for i in range(longitud, longitud + more):
        new_array[i] = 0

    return new_array


def mostrar(arr, longitud):
    indiceArr = 0

    for i in range(0, longitud):
        # cout << "i: " << *arr++ << endl;
        print(f"{i}: {arr[indiceArr + i]:.6g} ==> ", end="", flush=True)
        print(f"arr[{indiceArr + i}]")


if __name__ == "__main__":
    raise SystemExit(main())
