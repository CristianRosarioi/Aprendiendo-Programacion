# Sigue los datos desde el mensaje «Contenido final» hasta «Cantidad despues de clear».
def main():
    numeros = []
    i = 0

    numeros.append(10)
    numeros.append(20)
    numeros.append(30)

    # Contenido: 10, 20, 30
    numeros.insert(0 + 1, 15)

    # Inserta antes del indice 1.
    # Contenido: 10, 15, 20, 30
    del numeros[0 + 2]

    # Elimina el elemento del indice 2.
    # Contenido: 10, 15, 30
    numeros.pop()

    # Elimina el ultimo.
    # Contenido: 10, 15
    del numeros[4:]
    numeros.extend([99] * max(0, 4 - len(numeros)))

    # Amplia hasta cuatro elementos; los nuevos valen 99.
    # Contenido: 10, 15, 99, 99
    print("Contenido final:")

    i = 0

    while i < len(numeros):
        print(f"{numeros[i]} ", end="", flush=True)

        i += 1

    print(f"\nPrimero: {numeros[0]}")
    print(f"Ultimo: {numeros[-1]}")
    print(f"Cantidad: {len(numeros)}")
    numeros.clear()
    print(f"Cantidad despues de clear: {len(numeros)}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
