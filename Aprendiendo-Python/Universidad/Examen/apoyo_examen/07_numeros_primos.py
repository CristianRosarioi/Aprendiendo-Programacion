# Enunciado: Mostrar todos los números primos desde 30 hasta 300. Conceptos: ciclos for anidados, %, divisibilidad, contador de divisores.
def main():
    for numero in range(30, 300 + 1):
        divisores = 0

        # Se reinicia para cada nuevo candidato.
        for posible in range(1, numero + 1):
            # % devuelve el residuo; == 0 comprueba división exacta.
            if residuo(numero, posible) == 0:
                divisores += 1

                # Cada divisor exacto aumenta el conteo.
        # Después de examinar el propio número, ya están todos.
        if divisores == 2:
            # 1 y el propio número: definición de primo.
            print(f"{numero} ", end="", flush=True)

    # El último candidato es 300; después termina el for.
    print()

    return 0


def residuo(a, b):
    # En C++ el signo del residuo es el del dividendo.
    resto = abs(a) % abs(b)

    return -resto if a < 0 else resto


if __name__ == "__main__":
    raise SystemExit(main())
