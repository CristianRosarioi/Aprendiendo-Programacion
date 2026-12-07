# Una colección de tamaño variable crece al agregar cada nota.
notas = []

notas.append(8.5)
notas.append(9.0)
notas.append(7.5)
print(f"Cantidad de notas: {len(notas)}")

for i, nota in enumerate(notas, start=1):
    print(f"Nota {i}: {nota:.6g}")

if not notas:
    print("No hay notas")
