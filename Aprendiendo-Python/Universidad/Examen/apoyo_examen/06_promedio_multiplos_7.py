# Enunciado: Promediar los múltiplos de 7 de [inicio, final], con inicio < final. Conceptos: validación, while, %, contador, acumulador, promedio decimal.
import sys


def main():
    inicio = 0

    # Primer número que será examinado.
    final = 0

    # Último número que también será examinado.
    actual = 0

    # Avanza de uno en uno sin pasar del final.
    cantidad = 0

    # Cuenta SOLO los múltiplos encontrados.
    suma = 0

    # Acumula sus valores, no todos los del intervalo.
    print("Inicio y final (inicio < final): ", end="", flush=True)
    inicio = int(leer_palabra())
    final = int(leer_palabra())

    while inicio >= final:
        print("Intervalo invalido. Escriba ambos otra vez: ", end="", flush=True)
        inicio = int(leer_palabra())
        final = int(leer_palabra())

    actual = inicio

    # = asigna el punto de partida; == compara igualdad.
    while actual <= final:
        # <= incluye el límite final.
        if actual % 7 == 0:
            # % da el residuo; cero indica múltiplo.
            suma += actual

            # Agrega el valor al total anterior.
            cantidad += 1

            # Agrega uno a la cantidad de hallazgos.
        # Evita incrementar int si final es su mayor valor representable.
        if actual == final:
            break

        actual += 1

        # El progreso garantiza que el ciclo termina.
    if cantidad == 0:
        print("No hay multiplos de 7; no existe promedio.")
    else:
        # Convertir antes de dividir evita que int / int pierda decimales.
        promedio = float(suma) / cantidad
        print(f"Cantidad: {cantidad}, suma: {suma}, promedio: {promedio:.6g}")

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
