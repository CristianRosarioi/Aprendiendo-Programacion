# El entorno libera la memoria cuando deja de haber referencias al arreglo.
numero = 42

print(f"Valor dinamico: {numero}")

arreglo = [10, 20, 30]

print("Elementos del arreglo dinamico: ", end="", flush=True)

for valor in arreglo:
    print(f"{valor} ", end="", flush=True)

print()
