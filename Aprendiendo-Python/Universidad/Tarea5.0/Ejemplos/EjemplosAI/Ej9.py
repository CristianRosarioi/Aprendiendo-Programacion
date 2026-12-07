# Sigue cambiarPorValor, cambiarPorReferencia en el programa y observa la salida «Edad inicial».
def main():
    edad = 20

    print(f"Edad inicial: {edad}")
    cambiarPorValor(edad)
    print(f"Despues de pasar por valor: {edad}")
    edad = cambiarPorReferencia(edad)
    print(f"Despues de pasar por referencia: {edad}")

    return 0


def cambiarPorValor(numero):
    numero = 30


def cambiarPorReferencia(numero):
    numero = 40

    return numero


if __name__ == "__main__":
    raise SystemExit(main())
