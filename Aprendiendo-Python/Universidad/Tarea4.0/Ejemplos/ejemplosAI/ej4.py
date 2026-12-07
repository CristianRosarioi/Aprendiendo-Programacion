# Sigue los datos desde el mensaje «Numeros multiplicados por dos».
def main():
    numeros = []
    iter = 0

    numeros.append(5)
    numeros.append(10)
    numeros.append(15)

    iter = 0

    while iter != len(numeros):
        numeros[iter] = numeros[iter] * 2
        iter += 1

    print("Numeros multiplicados por dos:")

    iter = 0

    while iter != len(numeros):
        print(f"{numeros[iter]}")

        iter += 1

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
