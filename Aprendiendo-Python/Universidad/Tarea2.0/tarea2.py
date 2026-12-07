# Práctica tarea2: sigue los argumentos, los valores iniciales y el resultado del código.
def main():
    for numero in range(30, 300 + 1):
        esPrimo = True
        divisor = 2

        while divisor <= int(numero / divisor):
            if residuo(numero, divisor) == 0:
                esPrimo = False

                break

            divisor += 1

        if esPrimo:
            print(f"{numero} ", end="", flush=True)

    print()

    return 0


def residuo(a, b):
    # En C++ el signo del residuo es el del dividendo.
    resto = abs(a) % abs(b)

    return -resto if a < 0 else resto


if __name__ == "__main__":
    raise SystemExit(main())
