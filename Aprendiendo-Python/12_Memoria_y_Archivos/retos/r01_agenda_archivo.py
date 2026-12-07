# Guarda el teléfono como texto para conservar ceros iniciales.
try:
    with open("contactos.txt", "w", encoding="utf-8") as salida:
        for i in range(3):
            nombre = input("Nombre: ")
            telefono = input("Telefono: ")
            salida.write(f"{nombre} {telefono}\n")

    with open("contactos.txt", encoding="utf-8") as entrada:
        for linea in entrada:
            print(linea.rstrip("\n"))
except OSError:
    print("No se pudo acceder al archivo")

    raise SystemExit(1)
