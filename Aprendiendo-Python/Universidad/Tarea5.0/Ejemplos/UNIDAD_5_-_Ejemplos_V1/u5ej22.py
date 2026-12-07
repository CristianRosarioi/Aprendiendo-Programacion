# Sigue mayor en el programa y observa la salida «El mayor es».
def main():
    numeros = []

    numeros.append(34)
    numeros.append(55)
    numeros.append(47)
    print(f"El mayor es: {mayor(numeros)}")

    return 0


def mayor(arreglo):
    mayor = arreglo[0]

    for i in range(0, len(arreglo)):
        if arreglo[i] > mayor:
            mayor = arreglo[i]

    return mayor


if __name__ == "__main__":
    raise SystemExit(main())
