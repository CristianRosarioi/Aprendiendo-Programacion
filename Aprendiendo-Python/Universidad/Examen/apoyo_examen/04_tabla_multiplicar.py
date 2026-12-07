# Enunciado: Mostrar la tabla del número leído desde 1 hasta 10. Conceptos: for, variable de control, multiplicación.
import sys


def main():
    numero = 0

    # Es el número cuya tabla queremos estudiar.
    print("Numero para la tabla: ", end="", flush=True)
    numero = int(leer_palabra())

    # 1 inicia la tabla; <= 10 incluye el último factor; ++ suma 1.
    for factor in range(1, 10 + 1):
        print(f"{numero} x {factor} = {numero * factor}")

    # Cuando factor llega a 11, termina el recorrido.
    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
