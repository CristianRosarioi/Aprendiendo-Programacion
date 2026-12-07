# Práctica vect0: sigue los argumentos, los valores iniciales y el resultado del código.
def main():
    # Declaracion de vectores
    v1 = []

    # Crea un vector vacio
    v2 = [0.0] * 10

    # Crea un vector con 10 elementos con valor por defecto 0.0
    v3 = [3.33] * 5

    # Crea un vector con 5 elementos, cada uno con valor 3.33
    v4 = []

    # Crea un vector vacio de cadenas
    # push_back para agregar elementos al final del vector
    v1.append(1.23)
    v2.append(2.34)
    v3.append(103.44)
    v4.append("Ferreiras")

    # at(), size()
    # at(indice)  para accesar  elementos de los vectores
    # indice en el rango [ 0, size() - 1) ]
    print(f"{v1[0]:.6g}")
    print(f"{v2[1]:.6g}")
    print(f"{v3[len(v3) - 1]:.6g}")
    print(f"{v4[0]}")
    print(f"{v2[10]:.6g}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
