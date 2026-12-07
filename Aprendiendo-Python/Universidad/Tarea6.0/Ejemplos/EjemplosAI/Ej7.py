# Sigue intercambiar en el programa y observa la salida «ANTES DEL INTERCAMBIO».
def main():
    numero1 = [10]
    numero2 = [20]

    print("ANTES DEL INTERCAMBIO")
    print(f"Numero 1: {numero1[0]}")
    print(f"Numero 2: {numero2[0]}")
    intercambiar(numero1, numero2)
    print("\nDESPUES DEL INTERCAMBIO")
    print(f"Numero 1: {numero1[0]}")
    print(f"Numero 2: {numero2[0]}")

    return 0


def intercambiar(a, b):
    temporal = 0
    temporal = a[0]
    a[0] = b[0]
    b[0] = temporal


if __name__ == "__main__":
    raise SystemExit(main())
