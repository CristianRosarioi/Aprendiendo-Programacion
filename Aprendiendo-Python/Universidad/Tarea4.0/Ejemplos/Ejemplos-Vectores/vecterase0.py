# Práctica vecterase0: sigue los argumentos, los valores iniciales y el resultado del código.
def main():
    v = []

    # CARGAMOS ALGUNOS ELEMENTOS EN v
    v.append(1.23)
    v.append(12.33)
    v.append(13.44)
    v.append(14.55)
    v.append(15.66)
    v.append(16.77)
    v.append(17.88)

    # VEMOS EL CONTENIDO DEL VECTOR
    print("\n=> El contenido del <vector> es:\n\n", end="", flush=True)

    for k in range(0, len(v)):
        print(f"  {v[k]:.6g}", end="", flush=True)

    # BORRAMOS EL 6to. ELEMENTO
    del v[0 + 5]

    # begin() apunta a la posicion 1
    # VEMOS EL CONTENIDO DEL VECTOR
    print("\n\n=> El contenido ahora es: \n")

    for k in range(0, len(v)):
        print(f"  {v[k]:.6g}", end="", flush=True)

    # BORRAMOS LOS ELEMENTOS EN EL RANGO [3,4]
    del v[0 + 2:0 + 4]

    # VEMOS EL CONTENIDO DEL VECTOR
    print("\n\n=> El contenido ahora es: \n")

    for k in range(0, len(v)):
        print(f"  {v[k]:.6g}", end="", flush=True)

    print()

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
