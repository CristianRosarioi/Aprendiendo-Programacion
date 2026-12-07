# Práctica u2ej10: sigue los argumentos, los valores iniciales y el resultado del código.
def main():
    letra = chr(65)

    while ord(letra) < 91:
        print(f"{letra} ", end="", flush=True)
        letra = chr(ord(letra) + 1)

    print()

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
