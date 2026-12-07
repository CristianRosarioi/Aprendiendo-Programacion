# Práctica vect3: sigue los argumentos, los valores iniciales y el resultado del código.
import sys


def main():
    # Reemplazo estándar y multiplataforma para "limpiar" la pantalla mediante secuencias de escape ANSI
    print("\u001b[2J\u001b[1;1H", end="", flush=True)

    v1 = []
    iter1 = 0
    iter2 = 0
    real = 0.0

    print("\nENTRE VALORES REALES. PARA TERMINAR (Presione Ctrl+Z en Windows o Ctrl+D en Linux/Mac + Enter):\n")

    while True:
        datoValido1 = True

        try:
            real = float(leer_palabra())
        except (ValueError, EOFError, StopIteration):
            datoValido1 = False

        if not datoValido1:
            break

        v1.append(real)

    # Mostrando el contenido inicial del vector
    print("\n\nEl contenido actual del vector es: ", end="", flush=True)

    iter1 = 0

    while iter1 != len(v1):
        print(f"{v1[iter1]:.6g}  ", end="", flush=True)

        iter1 += 1

    # INSERCIÓN SEGURA: Verificamos que el vector tenga al menos 2 elementos para avanzar el iterador
    iter2 = 0

    if len(v1) >= 2:
        iter2 = iter2 + 2

        # Apunta a la tercera posición de v1
    else:
        iter2 = len(v1)

        # Si hay menos de 2, inserta al final
    # Al insertar, el método retorna un NUEVO iterador válido apuntando al elemento insertado
    v1.insert(iter2, 123.456)

    iter2 = iter2

    # Mostrando el contenido después de la inserción
    print("\n\nEl contenido actual del vector es (despues de insertar 123.456): ",
          end="", flush=True)

    iter1 = 0

    # Se vuelve a inicializar de forma segura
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
