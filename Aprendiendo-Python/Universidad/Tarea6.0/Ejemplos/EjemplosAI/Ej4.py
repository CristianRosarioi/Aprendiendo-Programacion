# Sigue los datos desde el mensaje «NUMEROS DEL ARREGLO».
def main():
    numeros = [10, 20, 30, 40, 50]
    ptr = numeros

    print("NUMEROS DEL ARREGLO")

    for i in range(0, 5):
        print(f"{ptr[i]}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
