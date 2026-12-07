# Práctica main: sigue los argumentos, los valores iniciales y el resultado del código.
from suma import suma


def main():
    print(f"{suma(3, 4)}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
