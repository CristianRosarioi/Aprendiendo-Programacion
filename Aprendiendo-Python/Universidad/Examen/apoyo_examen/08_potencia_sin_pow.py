# Enunciado: Calcular base^exponente por multiplicaciones, sin pow. Conceptos: double, int, while, *=, exponentes positivos, cero y negativos.
import sys


def main():
    baseNumero = 0.0

    # Número que se repite como factor.
    exponente = 0

    # Indica cuántas veces, y el signo indica si invertir.
    potencia = 1.0

    # Multiplicar por 1 no cambia nada; base^0 = 1.
    print("Base: ", end="", flush=True)
    baseNumero = float(leer_palabra())
    print("Exponente entero: ", end="", flush=True)
    exponente = int(leer_palabra())

    if (baseNumero == 0.0) and (exponente < 0):
        print("No existe: requeriria dividir entre cero.")

        return 0

    if exponente >= 0:
        pendientes = exponente

        # Copia para conservar el dato original.
        while pendientes > 0:
            potencia *= baseNumero

            # Equivale a potencia = potencia * base.
            pendientes -= 1

            # Restamos una multiplicación pendiente.
        # Con exponente cero no entra: permanece en 1.
    else:
        pendientes = exponente

        # Evitamos negar el mínimo valor de int.
        inversa = 1.0 / baseNumero

        # base no puede ser cero en esta rama.
        while pendientes < 0:
            potencia *= inversa

            # Para -3, multiplica 1/base tres veces.
            pendientes += 1

            # Se acerca a cero incluso para el mínimo int.
    print(f"Resultado: {potencia:.6g}")

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
