# Una función anónima calcula el cuadrado; la lista se ordena de menor a mayor.
al_cuadrado = lambda x: x * x

print(f"5 al cuadrado = {al_cuadrado(5)}")

notas = [7, 9, 8, 6]

notas.sort()
print("Notas ordenadas: ", end="", flush=True)

for n in notas:
    print(f"{n} ", end="", flush=True)

print()
