# Enunciado: Solicitar un intervalo con inicio estrictamente menor al final.
import sys


def main():
    inicio = 0
    final = 0

    # Dos extremos leidos por teclado.
    print("Inicio y final: ", end="", flush=True)
    inicio = int(leer_palabra())
    final = int(leer_palabra())

    while inicio >= final:
        # Igualdad e inversion son invalidas.
        print("Intervalo invalido. Escriba ambos otra vez: ", end="", flush=True)
        inicio = int(leer_palabra())
        final = int(leer_palabra())

        # El ciclo termina cuando inicio < final.
    print(f"Intervalo valido: {inicio} {final}")

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
