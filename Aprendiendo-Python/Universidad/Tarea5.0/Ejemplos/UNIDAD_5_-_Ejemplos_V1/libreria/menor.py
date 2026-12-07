# Sigue menor en el programa.
def menor(arreglo, cantidad):
    menor = arreglo[0]

    for i in range(0, cantidad):
        if arreglo[i] < menor:
            menor = arreglo[i]

    return menor
