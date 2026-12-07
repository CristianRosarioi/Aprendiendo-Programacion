# Sigue los datos desde el mensaje «Direccion de memoria en ptrNum1» hasta «El valor al que apunta ptrNum1 es». Las ubicaciones se muestran como etiquetas de variable e índice.
def main():
    numeros = [-10, 38, 95, 1, -17, 22, 33, 85]
    ptrNum1 = numeros
    indicePtrNum1 = 4

    # es -17
    ptrNum2 = numeros
    indicePtrNum2 = 2

    # es 95
    print(
        f"\nDireccion de memoria en ptrNum1: numeros[{indicePtrNum1}]\nDireccion de memoria en ptrNum2: numeros[{indicePtrNum2}]\n")

    if indicePtrNum1 > indicePtrNum2:
        print("ptrNum1 es mayor que ptrNum2")
    elif indicePtrNum1 < indicePtrNum2:
        print("ptrNum1 es menor que ptrNum2")
    else:
        print("ptrNum1 es igual que ptrNum2")

    print(
        f"\nEl valor al que apunta ptrNum1 es: {ptrNum1[indicePtrNum1]}\nEl valor al que apunta ptrNum2 es: {ptrNum2[indicePtrNum2]}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
