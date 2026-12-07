# Sigue los datos desde el mensaje «Contenido del vector».
def main():
    entradas = [""] * 5
    p = entradas
    indiceP = 0
    p[indiceP] = "Alitas Picantes Deshuesadas"
    indiceP += 1

    # nos movemos a la segunda posicion
    p[indiceP] = "Palitos Mozarella"
    p[indiceP + 2] = "Bastoncitos de Camarones"

    # P ya esta movido, cae en la 4ta posicion
    print("Contenido del vector:\n\n", end="", flush=True)

    for i in range(0, 5):
        print(f"[{i}]: {entradas[i]}")

    print()

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
