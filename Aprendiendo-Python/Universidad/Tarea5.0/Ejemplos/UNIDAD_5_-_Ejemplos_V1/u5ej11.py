# Sigue cambiaNumero en el programa y observa la salida «El valor de numero es».
def main():
    numero = [5]

    print(f"El valor de numero es: {numero[0]}")
    print(f"Numero esta en la siguiente direccion de RAM: numero[{0}]")
    numero[0] = cambiaNumero(numero[0])
    print(f"Dentro de main: {numero[0]}")

    return 0


def cambiaNumero(valor):
    valor += 2

    print(f"Estoy dentro de la funcion: {valor}")

    return valor


if __name__ == "__main__":
    raise SystemExit(main())
