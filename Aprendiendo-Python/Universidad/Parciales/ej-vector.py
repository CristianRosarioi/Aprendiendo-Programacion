# Práctica ej-vector: sigue los argumentos, los valores iniciales y el resultado del código.
def main():
    edades = []

    # Contenedor vacío: edades = []
    numero = 0

    # Variable temporal donde guardo un valor a la vez
    # 1. Asigno un valor a la variable
    numero = 25

    # 2. Le paso la variable a push_back para que la agregue al vector
    edades.append(numero)

    # Ahora edades = [25]
    # Reutilizo la misma variable con otro dato
    numero = 30

    edades.append(numero)

    # Ahora edades = [25, 30]
    # También puedes pasar el valor directo sin usar la variable:
    edades.append(18)

    # Ahora edades = [25, 30, 18]
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
