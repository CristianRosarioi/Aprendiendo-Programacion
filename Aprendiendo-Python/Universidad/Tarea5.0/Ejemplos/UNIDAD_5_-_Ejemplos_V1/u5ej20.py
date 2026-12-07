# Sigue mayor en el programa y observa la salida «El mayor es».
def main():
    CANTIDAD = 6
    numeros = [25, 9, 93, 33, 28, 55]

    print(f"El mayor es: {mayor(numeros, CANTIDAD)}")

    return 0


def mayor(arreglo, cantidad):
    mayor = arreglo[0]

    for i in range(0, cantidad):
        if arreglo[i] > mayor:
            mayor = arreglo[i]

    return mayor


if __name__ == "__main__":
    raise SystemExit(main())
