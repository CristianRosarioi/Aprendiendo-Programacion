# Práctica ptro0: sigue los argumentos, los valores iniciales y el resultado del código.
def main():
    x = [1.234]
    py = x

    # La direccion de una variable del mismo tipo
    pz = []
    pz = py

    # Otro puntero valido del mismo tipo
    # pz y py apuntan a la misma variable
    print(f"\n *pz = {pz[0]:.6g}\n\n *py = {py[0]:.6g}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
