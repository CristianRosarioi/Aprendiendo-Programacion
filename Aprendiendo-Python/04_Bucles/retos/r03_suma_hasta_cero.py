# Usa cero como señal de fin; no cuenta como dato.
import sys

# Una lectura por palabra admite tanto espacios como saltos de línea.
palabras = (palabra for linea in sys.stdin for palabra in linea.split())

suma = 0
cantidad = 0

while True:
    print("Numero (0 para terminar): ", end="", flush=True)
    numero = int(next(palabras))

    if numero == 0:
        break

    suma += numero
    cantidad += 1

print(f"Suma: {suma}")
print(f"Cantidad: {cantidad}")
