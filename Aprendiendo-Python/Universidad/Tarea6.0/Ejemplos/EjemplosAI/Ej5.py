# Sigue los datos desde el mensaje «Primer valor» hasta «Arreglo completo».
def main():
    numeros = [10, 20, 30]
    ptr = numeros
    indicePtr = 0

    print(f"Primer valor: {ptr[indicePtr]}")

    # Avanzar a la siguiente posicion
    indicePtr += 1

    print(f"Segundo valor: {ptr[indicePtr]}")

    # Aumentar el valor apuntado
    ptr[indicePtr] += 1

    print(f"Segundo valor aumentado: {ptr[indicePtr]}")
    print("Arreglo completo: ")

    for i in range(0, 3):
        print(f"{numeros[i]} ", end="", flush=True)

    print()

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
