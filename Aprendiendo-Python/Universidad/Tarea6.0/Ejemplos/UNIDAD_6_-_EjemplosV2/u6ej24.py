# Práctica u6ej24: sigue los argumentos, los valores iniciales y el resultado del código.
def main():
    numeros = [31, 19, 14, 74, 9]
    numerosPtr = numeros
    indice = 0

    while indice < 5:
        numerosPtr[indice] *= 2

        print(f"{indice}: {numerosPtr[indice]}")

        indice += 1

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
