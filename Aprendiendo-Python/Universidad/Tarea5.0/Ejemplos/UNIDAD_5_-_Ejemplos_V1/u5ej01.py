# Sigue despliegaMensaje, suma en el programa y observa la salida «Bienvenido a nuestra prueba».
def despliegaMensaje():
    print("Bienvenido a nuestra prueba\n", end="", flush=True)


def suma(a, b):
    return a + b


def main():
    despliegaMensaje()
    print(f"{suma(4, 15)}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
