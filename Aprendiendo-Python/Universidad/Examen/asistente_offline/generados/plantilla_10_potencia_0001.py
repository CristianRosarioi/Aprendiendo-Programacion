# Enunciado: Calcular potencia con multiplicaciones, sin pow.
import sys


def main():
    baseNumero = 0.0

    # Factor que se multiplica varias veces.
    exponente = 0

    # Signo negativo indica multiplicar su inversa.
    potencia = 1.0

    # El producto vacio (exponente 0) vale 1.
    print("Base y exponente entero: ", end="", flush=True)
    baseNumero = float(leer_palabra())
    exponente = int(leer_palabra())

    if (baseNumero == 0.0) and (exponente < 0):
        print("No se puede dividir entre cero.")

        return 0

    pendientes = exponente

    if exponente >= 0:
        while pendientes > 0:
            potencia *= baseNumero

            # Equivale a potencia = potencia * base.
            pendientes -= 1

            # Queda una multiplicacion menos.
    else:
        inversa = 1.0 / baseNumero

        # Base no nula, comprobada arriba.
        while pendientes < 0:
            potencia *= inversa
            pendientes += 1

            # Evita negar el minimo int.
    print(f"Resultado: {potencia:.6g}")

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
