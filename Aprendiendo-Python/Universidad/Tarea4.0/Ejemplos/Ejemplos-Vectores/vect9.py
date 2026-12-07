# Necesario para limpiar cin de forma robusta
import sys


def limpiarEntrada():
    # Restablece el estado de cin (quita el estado de error/EOF)
    descartar_linea()

    # Descarta todo el búfer restante hasta el salto de línea


def main():
    # Reemplazo multiplataforma para limpiar la pantalla (Secuencia ANSI)
    print("\u001b[2J\u001b[1;1H", end="", flush=True)

    vec1 = []
    vec2 = []
    vec3 = []
    iter1 = 0
    iter2 = 0
    real = 0.0

    # --- Llenado de vec1 ---
    print("ENTRE VALORES REALES PARA VEC1. PARA TERMINAR (Ctrl+Z en Win o Ctrl+D en Linux + Enter):\n")

    while True:
        datoValido1 = True

        try:
            real = float(leer_palabra())
        except (ValueError, EOFError, StopIteration):
            datoValido1 = False

        if not datoValido1:
            break

        vec1.append(real)

    limpiarEntrada()

    # Limpieza indispensable para poder volver a usar cin
    # --- Llenado de vec2 ---
    print("\nENTRE VALORES REALES PARA VEC2. PARA TERMINAR (Ctrl+Z o Ctrl+D + Enter):\n")

    while True:
        datoValido2 = True

        try:
            real = float(leer_palabra())
        except (ValueError, EOFError, StopIteration):
            datoValido2 = False

        if not datoValido2:
            break

        vec2.append(real)

    limpiarEntrada()

    # --- Llenado de vec3 ---
    print("\nENTRE VALORES REALES PARA VEC3. PARA TERMINAR (Ctrl+Z o Ctrl+D + Enter):\n")

    while True:
        datoValido3 = True

        try:
            real = float(leer_palabra())
        except (ValueError, EOFError, StopIteration):
            datoValido3 = False

        if not datoValido3:
            break

        vec3.append(real)

    # Limpiar pantalla antes de mostrar resultados
    print("\u001b[2J\u001b[1;1H", end="", flush=True)

    # Imprimir vec1 (Usando iterador manual con while)
    print("Data en el vector vec1 es: ")

    iter1 = 0

    while iter1 != len(vec1):
        print(f"{vec1[iter1]:.6g}  ", end="", flush=True)

        iter1 += 1

    # Imprimir vec2 (Usando iterador manual con while)
    print("\n\nData en el vector vec2 es: ")

    iter1 = 0

    while iter1 != len(vec2):
        print(f"{vec2[iter1]:.6g}  ", end="", flush=True)

        iter1 += 1

    # Imprimir vec3 (Usando iterador en ciclo for)
    print("\n\nData en el vector vec3: ")

    iter2 = 0

    while iter2 != len(vec3):
        print(f"{vec3[iter2]:.6g} ", end="", flush=True)

        iter2 += 1

    print("\n\n", end="", flush=True)

    # --- OPERACIONES DE COMPARACIÓN ---
    print("OPERACIONES DE COMPARACION ENTRE VECTORES\n")

    if vec1 != vec2:
        print("vec1 no es igual a vec2 ")
    else:
        print("vec1 es igual a vec2 ")

    if vec1 == vec3:
        print("vec1 es igual a vec3")
    else:
        print("vec1 no es igual a vec3 ")

    if vec1 < vec2:
        print("vec1 es menor que vec2 ")
    else:
        print("vec1 no es menor que vec2")

    if vec2 > vec1:
        print("vec2 es mayor que vec1")
    else:
        print("vec2 no es mayor que vec1 ")

    if vec2 >= vec1:
        print("vec2 es mayor o igual que vec1")
    else:
        print("vec2 no es mayor o igual que vec1 ")

    if vec1 <= vec2:
        print("vec1 es menor o igual que vec2 ")
    else:
        print("vec1 no es menor o igual que vec2")

    if vec1 > vec2:
        print("vec1 es mayor que vec2 ")
    else:
        print("vec1 es menor o igual que vec2")

    return 0


# Conserva el separador de la última palabra para los ejemplos que luego leen una línea.
pendiente = ""


def leer_caracter():
    global pendiente

    if pendiente:
        caracter, pendiente = pendiente, ""

        return caracter

    return sys.stdin.read(1)


def leer_letra():
    caracter = leer_caracter()

    while caracter and caracter.isspace():
        caracter = leer_caracter()

    if not caracter:
        raise EOFError("Se esperaba otro dato")

    return caracter


def leer_palabra():
    global pendiente
    palabra = leer_letra()
    caracter = leer_caracter()

    while caracter and not caracter.isspace():
        palabra += caracter

        caracter = leer_caracter()

    pendiente = caracter

    return palabra


def leer_linea_consola():
    inicial = leer_caracter()

    if inicial in ("", "\n"):
        return ""

    return inicial + sys.stdin.readline().rstrip("\n")


def descartar_linea():
    leer_linea_consola()


if __name__ == "__main__":
    raise SystemExit(main())
