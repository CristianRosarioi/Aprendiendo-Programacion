# Enunciado: Leer una cantidad de enteros, clasificarlos y sumar sus valores. Conceptos: for, contadores, acumulador, if / else if / else.
import sys


def main():
    cantidad = 0

    # Indica cuántas lecturas harán falta.
    numero = 0

    # Guarda el valor de la lectura actual.
    positivos = 0

    # Contadores comienzan en 0: aún no hay casos.
    negativos = 0
    ceros = 0
    suma = 0

    # Acumulador comienza en 0: elemento neutro de la suma.
    print("Cantidad positiva de numeros: ", end="", flush=True)
    cantidad = int(leer_palabra())

    while cantidad <= 0:
        print("Debe ser positiva. Cantidad: ", end="", flush=True)
        cantidad = int(leer_palabra())

    # La lectura se repite exactamente cantidad veces.
    for posicion in range(1, cantidad + 1):
        print(f"Numero {posicion}: ", end="", flush=True)
        numero = int(leer_palabra())

        suma += numero

        # Equivale a suma = suma + numero (valor variable).
        if numero > 0:
            positivos += 1

            # ++ añade exactamente 1 a un contador.
        elif numero < 0:
            negativos += 1
        else:
            ceros += 1

            # Si no es positivo ni negativo, vale cero.
    print(
        f"Positivos: {positivos}, negativos: {negativos}, ceros: {ceros}, suma: {suma}")

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
