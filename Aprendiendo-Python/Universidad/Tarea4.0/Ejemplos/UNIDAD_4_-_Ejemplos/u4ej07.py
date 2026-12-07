# Sigue print en el programa y observa la salida «comidas.size()».
def main():
    comidas = []
    bebidas = []
    ite = 0

    bebidas.append("Pina Colada")
    bebidas.append("Vino Carbernet Sauvignon")
    bebidas.append("Vino Pinot Noir")
    bebidas.append("Vino Tempranillo")
    bebidas.append("Vino Merlot")
    bebidas.append("Cerveza Beck's")
    comidas.append("Ravioli relleno de espinacas")
    comidas.append("Canelones rellenos de carne")
    comidas.append("Lasagna de pollo")
    comidas.append("Crema de auyama")
    comidas.append("Ravioli relleno de hongos")
    comidas.append("Alitas en salsa BBQ")
    comidas.append("Costillas Babyback")
    comidas.append("Ribeye 16oz")
    comidas.append("Chivo guisado picante")
    print(f"comidas.size()  : {len(comidas)}")
    print(
        f"comidas.empty() : {(("Vacio" if (len(comidas) == 0) else "Tiene elementos"))}")
    print(f"comidas.at(5)   : {comidas[5]}")
    ite = comidas.index(
        "Ribeye 16oz") if "Ribeye 16oz" in comidas else len(comidas)
    print(f"comidas.find(\"Ribeye 16oz\"): {comidas[ite]}")

    # ite = 8
    mostrar(comidas)
    print("comidas.erase(ite)")
    del comidas[ite]
    mostrar(comidas)
    print("comidas.insert(ite - 4, \"Spaguetti a la bolognesa\")")
    comidas.insert(ite - 4, "Spaguetti a la bolognesa")
    mostrar(comidas)
    print("comidas.pop_back()")
    comidas.pop()
    mostrar(comidas)
    print("comidas.swap(bebidas)")

    comidas, bebidas = bebidas, comidas

    mostrar(comidas)

    return 0


def mostrar(x):
    print()

    ite = 0

    while ite != len(x):
        print(f"{x[ite]}")

        ite += 1

    print("\n")


if __name__ == "__main__":
    raise SystemExit(main())
