# Enunciado: Leer N enteros y contar positivos, negativos y ceros.
import sys


def main():
    cantidad = 0

    # Numero de lecturas que se realizaran.
    positivos = 0
    negativos = 0
    ceros = 0

    # Contadores en cero.
    suma = 0

    # Acumulador en cero: elemento neutro de la suma.
    print("Cantidad positiva: ", end="", flush=True)
    cantidad = int(leer_palabra())

    while cantidad <= 0:
        print("Debe ser positiva. Otra cantidad: ", end="", flush=True)
        cantidad = int(leer_palabra())

    for i in range(0, cantidad):
        # N lecturas, desde 0 hasta N-1.
        numero = 0

        # Valor actual; se lee antes de usarlo.
        print("Numero: ", end="", flush=True)
        numero = int(leer_palabra())

        suma += numero

        # Acumula el valor, no solamente uno.
        if numero > 0:
            positivos += 1
        elif numero < 0:
            negativos += 1
        else:
            ceros += 1

        # Cada dato pertenece a una sola categoria.
    print(
        f"Positivos: {positivos}, negativos: {negativos}, ceros: {ceros}, suma: {suma}")

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
