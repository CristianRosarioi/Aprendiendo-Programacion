# Sigue los datos desde el mensaje «*ptr2» hasta «*ptr3».
def main():
    valor = [22]
    valor2 = [33]
    valor3 = [44]
    ptr = valor2

    # ptr = &valor2; error: assignment of read-only variable 'ptr'
    # No es posible hacer que el puntero apunte a otra direccion de memoria
    # Es un puntero constante (la variable puntero es una constante)
    # error: ptr = &valor3;
    # OK   : *ptr = 500;
    ptr[0] = valor[0]
    ptr2 = valor2

    # *ptr2 = 34; error: assignment of read-only location '* ptr2'
    # No es posible cambiar el contenido del valor al que apunta el puntero
    # Es un puntero de constante (apunta a una constante)
    # error: *ptr2 = 500;
    # OK   : ptr2 = &valor3;
    ptr2 = valor
    ptr3 = valor3

    # No es posible cambiar ni el valor al que apunta el puntero
    # ni tampoco hacer que el puntero apunte a otro valor
    # Es un puntero constante que apunta a una constante
    # error: ptr3 = &valor2;
    # error: *ptr3 = 500;
    print(f"ptr = valor2[{0}]")
    print(f"*ptr = {ptr[0]}")
    print(f"ptr2 = valor[{0}]")
    print(f"*ptr2 = {ptr2[0]}")
    print(f"ptr3 = valor3[{0}]")
    print(f"*ptr3 = {ptr3[0]}")

    arreglo = [2, 4, 5]

    print(f"arreglo[{0}]")
    print(f"{arreglo[0]}")
    print(f"{arreglo[0]}")
    print(f"{arreglo[1]}")
    print(f"{arreglo[0] + 1}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
