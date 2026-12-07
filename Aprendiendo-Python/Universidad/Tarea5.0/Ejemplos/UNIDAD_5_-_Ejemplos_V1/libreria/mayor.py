# Sigue mayor en el programa.
def mayor(arreglo, cantidad):
    mayor = arreglo[0]

    for i in range(0, cantidad):
        if arreglo[i] > mayor:
            mayor = arreglo[i]

    return mayor
