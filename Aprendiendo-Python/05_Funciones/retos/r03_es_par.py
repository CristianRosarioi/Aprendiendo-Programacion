# Comprueba si el residuo al dividir entre dos es cero.
import sys

# Una lectura por palabra admite tanto espacios como saltos de línea.
palabras = (palabra for linea in sys.stdin for palabra in linea.split())


def es_par(numero):
    return numero % 2 == 0


print("Numero: ", end="", flush=True)
numero = int(next(palabras))
print("Es par" if es_par(numero) else "Es impar")
