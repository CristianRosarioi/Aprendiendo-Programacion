# Enunciado: Mostrar numeros primos en el intervalo elegido.
import sys


def main():
    inicio = 0

    # Primer extremo del intervalo.
    final = 0

    # Ultimo extremo del intervalo.
    print("Inicio y final: ", end="", flush=True)
    inicio = int(leer_palabra())
    final = int(leer_palabra())

    # Se repite mientras inicio >= final: la igualdad tambien es invalida.
    while inicio >= final:
        print("Intervalo invalido. Inicio y final otra vez: ", end="", flush=True)
        inicio = int(leer_palabra())
        final = int(leer_palabra())

    print("Primos: ", end="", flush=True)

    actual = inicio

    while actual <= final:
        if (True) and (actual >= 2):
            divisores = 0

            # Se reinicia por cada candidato.
            # Basta buscar entre 2 y actual/2: no hay otros divisores propios.
            for posible in range(2, int(actual / 2) + 1):
                if residuo(actual, posible) == 0:
                    divisores += 1

            if divisores == 0:
                print(f"{actual} ", end="", flush=True)

        if actual == final:
            break

        # Evita desbordar al avanzar.
        actual += 1

    print()

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())


def residuo(a, b):
    # En C++ el signo del residuo es el del dividendo.
    resto = abs(a) % abs(b)

    return -resto if a < 0 else resto


if __name__ == "__main__":
    raise SystemExit(main())
