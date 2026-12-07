# Sigue los datos desde el mensaje «ENTRE VALORES REALES. PARA TERMINAR (Ctrl+Z en Windows o Ctrl+D en Linux/Mac + Enter)».
import sys


def main():
    # Reemplazo estándar multiplataforma para limpiar la pantalla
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

    while iter1 != len(v1):
        print(f"{v1[iter1]:.6g}  ", end="", flush=True)

        iter1 += 1

    # --- BORRADO SEGURO POR RANGO ---
    # Verificamos que el vector tenga al menos 3 elementos para poder iniciar el borrado en el 3er elemento (índice 2)
    if len(v1) >= 3:
        iter2 = 0 + 2

        # Apunta al tercer elemento con seguridad
        # Calculamos de forma dinámica el límite superior para no sobrepasar v1.end()
        iter_limite = 0

        if len(v1) >= 5:
            iter_limite = iter2 + 3

            # Si hay suficientes elementos, borra exactamente 3 elementos
        else:
            iter_limite = len(v1)

            # Si hay menos de 5, borra de forma segura desde el 3ro hasta el final
        # Borra los elementos en el rango [iter2, iter_limite) - El límite superior es exclusivo
        del v1[iter2:iter_limite]
        print("\n\n--- Elementos borrados con exito ---", end="", flush=True)
    else:
        print("\n\n[Aviso]: El vector es demasiado corto (menos de 3 elementos). No se realizo el borrado.", end="", flush=True)

    # Imprimir el contenido final del vector
    print("\n\nEl contenido actual del vector es: ")

    iter1 = 0

    # Se reinicializa obligatoriamente porque .erase() invalida los iteradores previos
    while iter1 != len(v1):
        print(f"{v1[iter1]:.6g}  ", end="", flush=True)

        iter1 += 1

    print()

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
