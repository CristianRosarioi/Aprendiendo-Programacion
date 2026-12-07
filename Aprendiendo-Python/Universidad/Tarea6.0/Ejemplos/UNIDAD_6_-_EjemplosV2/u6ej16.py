# Sigue los datos desde el mensaje «La direccion de numero es» hasta «El valor de numero es».
def main():
    numero = [19]
    puntero = numero

    print(
        f"La direccion de numero es  : numero[{0}]\nEl contenido de puntero es : numero[{0}]\nLo que apunta el puntero es: {puntero[0]}")

    # cambiar valor de numero a traves del puntero
    puntero[0] += 3

    print(f"El valor de numero es: {numero[0]}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
