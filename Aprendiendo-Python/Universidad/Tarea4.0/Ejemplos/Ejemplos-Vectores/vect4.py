# Sigue los datos desde el mensaje «ENTRE VALORES REALES. PARA TERMINAR (Ctrl+Z en Windows o Ctrl+D en Linux/Mac + Enter)» hasta «Presione ENTER para terminar».
import sys


def main():
    # Reemplazo multiplataforma y estándar para limpiar la pantalla
    print("\u001b[2J\u001b[1;1H", end="", flush=True)
    print("\n")

    v1 = []

    # Crea el objeto vector v1 de flotantes, vacío
    iter1 = 0
    iter2 = 0

    # Crea objetos iterator
    real = 0.0

    print("ENTRE VALORES REALES. PARA TERMINAR (Ctrl+Z en Windows o Ctrl+D en Linux/Mac + Enter):\n")

    while True:
        datoValido1 = True

        try:
            real = float(leer_palabra())
        except (ValueError, EOFError, StopIteration):
            datoValido1 = False

        if not datoValido1:
            break

        v1.append(real)

    # Accediendo al vector usando el iterador
    print("\n\nEl contenido actual del vector es: ")

    iter1 = 0

    # begin() retorna un iterador al primer elemento
    while iter1 != len(v1):
        # end() retorna un iterador a la posición (último_elemento + 1)
        print(f"{v1[iter1]:.6g}  ", end="", flush=True)

        # El iterador es desreferenciado con '*'
        iter1 += 1

        # El iterador es incrementado
    # --- INSERCIÓN MÚLTIPLE SEGURA ---
    iter2 = 0

    if len(v1) >= 2:
        iter2 = iter2 + 2

        # Apunta con seguridad al tercer elemento (índice 2)
    else:
        iter2 = len(v1)

        # Si hay menos de 2 elementos, se insertarán al final
    # Inserta 5 copias del valor 123.456 a partir de la posición apuntada por iter2
    v1[iter2:iter2] = [123.456] * 5

    # Imprimir el contenido final del vector
    print("\n\nEl contenido actual del vector es (luego de insertar 5 copias de 123.456): ")

    iter1 = 0

    # Se vuelve a inicializar debido a la invalidación de iteradores tras modificar el tamaño
    while iter1 != len(v1):
        print(f"{v1[iter1]:.6g}  ", end="", flush=True)

        iter1 += 1

    print("\n")

    # Reemplazo de system("PAUSE") para que sea multiplataforma y estándar
    print("Presione ENTER para terminar . . .", end="", flush=True)

    # Limpia cualquier bandera de error del ciclo while anterior
    descartar_linea()

    # Descarta caracteres residuales
    leer_caracter()

    # Espera una pulsación de tecla Enter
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
