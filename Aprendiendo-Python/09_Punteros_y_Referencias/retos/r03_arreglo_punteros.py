# Recorre el mismo arreglo a través de un segundo nombre y suma sus elementos.
numeros = [10, 20, 30, 40, 50]
referencia = numeros
suma = 0

for valor in referencia:
    suma += valor

print(f"Suma: {suma}")
print("Primer elemento: numeros[0]")
