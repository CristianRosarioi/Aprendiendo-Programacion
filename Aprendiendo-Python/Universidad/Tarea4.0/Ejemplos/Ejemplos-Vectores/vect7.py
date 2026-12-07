# Necesario para limpiar cin con seguridad
import sys


def limpiarEntrada():
    descartar_linea()


def main():
    # Reemplazo estándar multiplataforma para limpiar la pantalla
    print("\u001b[2J\u001b[1;1H", end="", flush=True)

    v1 = []
    v2 = []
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

    print("\nData en el vector v1 es: ")

    iter1 = 0

    while iter1 != len(v1):
        print(f"{v1[iter1]:.6g}  ", end="", flush=True)

        iter1 += 1

    print()

    # --- Llenado de v2 ---
    limpiarEntrada()

    # Limpieza del flujo heredado del primer ciclo
    print("\nENTRE VALORES REALES PARA V2. PARA TERMINAR (Ctrl+Z o Ctrl+D + Enter):\n")

    while True:
        datoValido2 = True

        try:
            real = float(leer_palabra())
        except (ValueError, EOFError, StopIteration):
            datoValido2 = False

        if not datoValido2:
            break

        v2.append(real)

    print("\nData en el vector v2 es: ")

    iter1 = 0

    while iter1 != len(v2):
        print(f"{v2[iter1]:.6g}  ", end="", flush=True)

        iter1 += 1

    print()

    # --- USO DE assign() ---
    # CONTROL DE SEGURIDAD: Evita un volcado de memoria si v1 tiene menos de 4 elementos
    print("\n--- Aplicando v1.assign() ---")

    if len(v1) >= 4:
        # Reemplaza el contenido de v1 por el rango desde el índice 1 hasta el 3 (el límite superior es exclusivo)
        v1 = v1[0 + 1:0 + 4]

        print("Data en el vector v1 (sub-rango copiado): ")

        iter2 = 0

        while iter2 != len(v1):
            print(f"{v1[iter2]:.6g} ", end="", flush=True)

            iter2 += 1
    else:
        print(
            "[Aviso]: v1 tiene menos de 4 elementos. No se pudo extraer el rango de forma segura.")

    print("\n\n", end="", flush=True)

    # Asigna al vector v2 exactamente 5 elementos, todos inicializados con el valor 7
    v2 = [7] * 5

    print("Data en el vector v2 (asignacion explicita de 5 sietes): ")

    iter3 = 0

    while iter3 != len(v2):
        print(f"{v2[iter3]:.6g} ", end="", flush=True)

        iter3 += 1

    print()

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
