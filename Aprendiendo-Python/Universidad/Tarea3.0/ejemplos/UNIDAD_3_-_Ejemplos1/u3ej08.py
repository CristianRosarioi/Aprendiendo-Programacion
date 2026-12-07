# Práctica u3ej08: sigue los argumentos, los valores iniciales y el resultado del código.
def main():
    pais = "Republica Dominicana"
    ite = 0

    while ite != len(pais):
        print(f"{pais[ite]}")

        ite += 1

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
