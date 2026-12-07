# Práctica vect2: sigue los argumentos, los valores iniciales y el resultado del código.
import sys


def main():
    v1 = []
    iter1 = 0
    iter2 = 0

    # Eliminado iter3 que no se usaba
    real = 0.0

    # LIMPIAR PANTALLA DE FORMA ESTÁNDAR:
    # Envía una secuencia de escape ANSI para limpiar la terminal. Funciona en Windows, Linux y macOS.
    print("\u001b[2J\u001b[1;1H", end="", flush=True)
    print("\nENTRE VALORES REALES. PARA TERMINAR, CTRL+Z DOS VECES (o CTRL+D en Linux/Mac):\n")

    while True:
        datoValido1 = True

        try:
            real = float(leer_palabra())
        except (ValueError, EOFError, StopIteration):
            datoValido1 = False

        if not datoValido1:
            break

        v1.append(real)

    # Accediendo al vector usando el iterator
    iter1 = 0

    iter2 = len(v1)

    desplazamiento = iter2 - iter1

    print(
        f"\n\ndesplazamiento = iter2 - iter1: {desplazamiento}", end="", flush=True)
    print("\nEl contenido actual del vector es: \n")

    iter1 = 0

    # begin() retorna un puntero al primer elemento
    while iter1 != len(v1):
        # end() retorna puntero a la posición (ultimo_elemento + 1)
        print(f"{v1[iter1]:.6g}  ", end="", flush=True)

        # el iterator puede ser "desreferenciado"
        iter1 += 1

        # el iterator puede ser incrementado
    print()

    # Salto de línea final para limpiar la salida
    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
