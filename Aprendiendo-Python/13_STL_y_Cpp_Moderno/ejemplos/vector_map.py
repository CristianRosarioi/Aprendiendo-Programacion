# Una materia es la clave; recorre el diccionario en orden de clave, como std::map.
notas = {"Matematicas": 8.5, "Programacion": 9.0, "Fisica": 7.5}

print("Calificacion de Programacion:", format(notas["Programacion"], ".6g"))
print("\nTodas las calificaciones:")

for materia in sorted(notas):
    print(f"{materia} -> {notas[materia]:.6g}")
