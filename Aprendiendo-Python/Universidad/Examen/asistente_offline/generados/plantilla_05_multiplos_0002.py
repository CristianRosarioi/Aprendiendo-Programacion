# Enunciado: Calcular cantidad de multiplos de 5 en un intervalo.
def main():
    inicio = 0

    # Primer extremo del intervalo.
    final = 0

    # Ultimo extremo del intervalo.
    inicio = 22

    # Extremo fijo elegido al generar.
    final = 234

    # Al ser fijos se verifico al generar que inicio < final.
    divisor = 5

    # Divisor no nulo elegido al generar.
    cantidad = 0

    # Contador: inicia en cero.
    # Se prueba cada entero; las comparaciones de bordes deciden inclusion.
    actual = inicio

    # Valor en examen; avanzara uno a uno.
    while actual <= final:
        # % devuelve el residuo; == comprueba igualdad, = asigna.
        if residuo(actual, divisor) == 0:
            cantidad += 1

            # Suma una coincidencia al contador.
        # Sin este corte, incrementar final cuando vale INT_MAX desbordaria.
        if actual == final:
            break

        actual += 1

        # Garantiza progreso hacia el final.
    print(f"Cantidad: {cantidad}")

    return 0


def residuo(a, b):
    # En C++ el signo del residuo es el del dividendo.
    resto = abs(a) % abs(b)

    return -resto if a < 0 else resto


if __name__ == "__main__":
    raise SystemExit(main())
