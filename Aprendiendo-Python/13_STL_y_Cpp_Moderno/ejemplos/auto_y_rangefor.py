# Recorre los valores directamente sin usar índices.
x = 42
nota = 8.5

print(f"x = {x}, nota = {nota:.6g}")

notas = [8, 9, 7, 6]

print("Mis notas: ", end="", flush=True)

for n in notas:
    print(f"{n} ", end="", flush=True)

print()
