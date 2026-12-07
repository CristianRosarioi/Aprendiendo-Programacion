# Enunciado: Calcular promedio de multiplos de 7 en un intervalo.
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

    divisor = 7

    # Divisor no nulo elegido al generar.
    suma = 0

    # Acumulador: inicia en cero.
    cantidad = 0

    # Contador: inicia en cero.
    # Se prueba cada entero; las comparaciones de bordes deciden inclusion.
    actual = inicio

    # Valor en examen; avanzara uno a uno.
    while actual <= final:
        # % devuelve el residuo; == comprueba igualdad, = asigna.
        if (True) and (residuo(actual, divisor) == 0):
            suma += actual

            # Suma el valor seleccionado.
            cantidad += 1

            # Suma una coincidencia al contador.
        # Sin este corte, incrementar final cuando vale INT_MAX desbordaria.
        if actual == final:
            break

        actual += 1

        # Garantiza progreso hacia el final.
    if cantidad == 0:
        print("No hay elementos; no existe promedio.")
    else:
        # Convertir ANTES de dividir conserva la parte decimal.
        promedio = float(suma) / cantidad
        print(f"Promedio: {promedio:.6g}")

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
