# Parte del primer dato: usar cero como extremo fallaría en una lista de negativos.
import sys

# Una lectura por palabra admite tanto espacios como saltos de línea.
palabras = (palabra for linea in sys.stdin for palabra in linea.split())

numeros = []

for i in range(5):
    print("Numero: ", end="", flush=True)
    numero = int(next(palabras))
    numeros.append(numero)

mayor = numeros[0]

for numero in numeros:
    if numero > mayor:
        mayor = numero

menor = numeros[0]

for numero in numeros:
    if numero < menor:
        menor = numero

print(f"Mayor: {mayor}")
print(f"Menor: {menor}")
