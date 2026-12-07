# Necesario para limpiar cin con seguridad
import sys


def limpiarEntrada():
    descartar_linea()


def main():
    # Reemplazo multiplataforma y estándar para limpiar la pantalla
    print("\u001b[2J\u001b[1;1H", end="", flush=True)

    v1 = []
    v2 = []
    v3 = []
    iter1 = 0
    iter2 = 0
    iter3 = 0
    real = 0.0

    # --- Llenado de v1 ---
    print("ENTRE VALORES REALES PARA V1. PARA TERMINAR (Ctrl+Z en Windows o Ctrl+D en Linux + Enter):\n")

    while True:
        datoValido1 = True

        try:
            real = float(leer_palabra())
        except (ValueError, EOFError, StopIteration):
            datoValido1 = False

        if not datoValido1:
            break

        v1.append(real)

    limpiarEntrada()
    print("\nData en el vector v1 es: ")

    iter1 = 0

    while iter1 != len(v1):
        print(f"{v1[iter1]:.6g}  ", end="", flush=True)

        iter1 += 1

    print()

    # --- Llenado de v2 ---
    print("\nENTRE VALORES REALES PARA VEC2. PARA TERMINAR (Ctrl+Z o Ctrl+D + Enter):\n")

    while True:
        datoValido2 = True

        try:
            real = float(leer_palabra())
        except (ValueError, EOFError, StopIteration):
            datoValido2 = False

        if not datoValido2:
            break

        v2.append(real)

    limpiarEntrada()
    print("\nData en el vector v2 es: ")

    iter1 = 0

    while iter1 != len(v2):
        print(f"{v2[iter1]:.6g}  ", end="", flush=True)

        iter1 += 1

    print()

    # --- DEMOSTRACIÓN DE: capacity(), clear(), empty, pop_back(), size() ---
    print(f"\nLa capacity del vector v1 es: {"no expuesta por list"}")
    print(f"    El size del vector v1 es: {len(v1)}")
    v1.clear()

    # Elimina todos los elementos de v1
    print("\n--- vector v1 despues de clear() ---")
    print(f"La capacity del vector v1 es: {"no expuesta por list"}")
    print(f"    El size del vector v1 es: {len(v1)}")

    if len(v1) == 0:
        # Equivalente a v1.empty() == true
        print("Es que esta vacio de verdad, zoqueta !!")

    # CONTROL DE SEGURIDAD: Evita un crash si v2 se encuentra vacío
    print("\n--- Manipulando el final de v2 ---")

    if not (len(v2) == 0):
        print(f"El ultimo elemento en v2 es : {v2[-1]:.6g}")
        v2.pop()

        # Elimina el último elemento
        if not (len(v2) == 0):
            print(
                f"Despues de pop_back(), El nuevo ultimo elemento en v2 es : {v2[-1]:.6g}")
        else:
            print("Despues de pop_back(), el vector v2 ha quedado completamente vacio.")
    else:
        print("[Aviso]: v2 esta vacio. No se puede usar back() ni pop_back().")

    # --- Llenado de v3 ---
    print("\nENTRE VALORES REALES PARA V3. PARA TERMINAR (Ctrl+Z o Ctrl+D + Enter): \n")

    while True:
        datoValido3 = True

        try:
            real = float(leer_palabra())
        except (ValueError, EOFError, StopIteration):
            datoValido3 = False

        if not datoValido3:
            break

        v3.append(real)

    limpiarEntrada()
    print("\nData en el vector v3: ")

    iter2 = 0

    while iter2 != len(v3):
        print(f"{v3[iter2]:.6g} ", end="", flush=True)

        iter2 += 1

    print("\n\n", end="", flush=True)

    # --- DEMOSTRACIÓN DE: swap() ---
    v2, v3 = v3, v2

    # Intercambia de forma eficiente los contenidos de v2 y v3
    print("DATOS EN LOS VECTORES DESPUES DEL swap:\n", end="", flush=True)
    print("Data en el vector v2: ")

    iter3 = 0

    while iter3 != len(v2):
        print(f"{v2[iter3]:.6g} ", end="", flush=True)

        iter3 += 1

    print("\nData en el vector v3: ")

    iter2 = 0

    while iter2 != len(v3):
        print(f"{v3[iter2]:.6g} ", end="", flush=True)

        iter2 += 1

    print("\n\n", end="", flush=True)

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
