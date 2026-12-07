# Sigue los datos desde el mensaje «Contenido del arreglo -numeros» hasta «Despliega el contenido del arreglo desde».
def main():
    SIZE = 8
    numeros = [5, 10, 15, 20, 25, 30, 35, 40]
    numPtr = []
    indiceNumPtr = 0
    contador = 0
    indiceNumPtr = 0
    numPtr = numeros

    print("Contenido del arreglo -numeros-\n", end="", flush=True)

    contador = 0

    while contador < SIZE:
        print(f"{numPtr[indiceNumPtr]}  ", end="", flush=True)

        indiceNumPtr += 1
        contador += 1

    print("\n\nDespliega el contenido del arreglo desde\nel ultimo elemento hasta el primero:\n", end="", flush=True)

    contador = 0

    while contador < SIZE:
        indiceNumPtr -= 1

        print(f"{numPtr[indiceNumPtr]}  ", end="", flush=True)

        contador += 1

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
