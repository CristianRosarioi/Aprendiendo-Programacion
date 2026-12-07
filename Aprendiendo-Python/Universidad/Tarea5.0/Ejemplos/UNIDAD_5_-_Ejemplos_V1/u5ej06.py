# Sigue suma en el programa y observa la salida «Invocando funcion con 2 parametros».
def main():
    num1 = 3
    num2 = 6

    print(f"Invocando funcion con 2 parametros: {suma(num1, num2)}")
    print(f"Invocando funcion con 3 parametros: {suma(num1, num2, 1)}")

    return 0


def suma(a, b, c=0):
    return a + b + c


if __name__ == "__main__":
    raise SystemExit(main())
