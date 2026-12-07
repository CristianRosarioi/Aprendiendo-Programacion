# Contrasta modificar una copia local con cambiar el valor que conserva el llamador.
import sys

# Una lectura por palabra admite tanto espacios como saltos de línea.
palabras = (palabra for linea in sys.stdin for palabra in linea.split())


def doblar_por_valor(numero):
    numero *= 2  # Solo cambia el nombre local.


def doblar_por_referencia(celda):
    celda[0] *= 2


print("Numero: ", end="", flush=True)
numero = int(next(palabras))
doblar_por_valor(numero)
print(f"Por valor: {numero}")

celda = [numero]

doblar_por_referencia(celda)
print(f"Por referencia: {celda[0]}")
