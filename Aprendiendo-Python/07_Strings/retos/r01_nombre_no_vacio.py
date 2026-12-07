# Comprueba que haya texto antes de acceder a la posición cero.
nombre = input("Nombre completo: ")

if not nombre:
    print("Error: nombre vacio")

    raise SystemExit(1)

print(f"Longitud: {len(nombre)}")
print(f"Primera letra: {nombre[0]}")
