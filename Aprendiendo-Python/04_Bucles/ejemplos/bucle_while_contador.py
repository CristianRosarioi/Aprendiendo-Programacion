# Un contador controla cuántos números se suman.
import sys

# Una lectura por palabra admite tanto espacios como saltos de línea.
palabras = (palabra for linea in sys.stdin for palabra in linea.split())

print("Cuantos numeros quiere sumar? ", end="", flush=True)
cantidad = int(next(palabras))

suma = 0
i = 0

while i < cantidad:
    print(f"Numero {i + 1}: ", end="", flush=True)
    num = int(next(palabras))

    suma += num
    i += 1

print(f"Suma total: {suma}")
