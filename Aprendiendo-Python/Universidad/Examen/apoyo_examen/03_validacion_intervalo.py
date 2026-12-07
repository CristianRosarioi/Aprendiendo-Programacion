# Enunciado: Leer dos enteros hasta que el primero sea menor que el segundo. Conceptos: while, comparación >= y validación antes de continuar.
import sys


def main():
    inicio = 0

    # Primer extremo que debe resultar estrictamente menor.
    final = 0

    # Segundo extremo del intervalo.
    print("Inicio y final: ", end="", flush=True)
    inicio = int(leer_palabra())
    final = int(leer_palabra())

    # >= incluye los extremos iguales, que tampoco forman intervalo válido.
    while inicio >= final:
        print("Intervalo invalido; escriba inicio < final: ", end="", flush=True)
        inicio = int(leer_palabra())
        final = int(leer_palabra())

        # Cambiar ambos permite corregir cualquiera.
    # Al salir del while sabemos que inicio < final.
    print(f"Intervalo valido: [{inicio}, {final}]")

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
