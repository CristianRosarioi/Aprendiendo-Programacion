# Convierte cada letra a minúscula antes de buscarla entre las cinco vocales.
nombre = input("Nombre completo: ")

total = 0

for letra in nombre.lower():
    if letra in "aeiou":
        total += 1

print(f"Vocales: {total}")
